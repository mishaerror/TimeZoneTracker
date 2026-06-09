using System.Media;
using TimeZoneTracker.Employees;

namespace TimeZoneTracker
{
    // Modified by AI on 06/09/2026. Edit #3.
    public partial class Dashboard : Form
    {
        private readonly EmployeeRepository _repository = new EmployeeRepository();
        private readonly EmployeeStatusService _statusService = new EmployeeStatusService();
        private List<Employee> _employees = new List<Employee>();

        // Tracks the online status of each employee (by Id) from the previous timer tick.
        // Used to detect changes and play a sound when any status flips.
        private Dictionary<Guid, bool> _previousStatuses = new Dictionary<Guid, bool>();

        public Dashboard()
        {
            InitializeComponent();
        }

        // Loads employees on form load and shows a warning if any timezone IDs are invalid.
        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            timerRefresh.Start();
        }

        private void LoadEmployees()
        {
            var allEmployees = _repository.LoadAll();
            var invalid = new List<Employee>();
            var valid = new List<Employee>();

            foreach (var emp in allEmployees)
            {
                try
                {
                    TimeZoneInfo.FindSystemTimeZoneById(emp.TimeZoneId);
                    valid.Add(emp);
                }
                catch (TimeZoneNotFoundException)
                {
                    invalid.Add(emp);
                }
            }

            _employees = valid;

            if (invalid.Count > 0)
            {
                var names = string.Join(", ", invalid.ConvertAll(e => e.Name));
                MessageBox.Show($"Some employees were skipped due to invalid timezone IDs: {names}",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshListView();
        }

        // Refreshes the ListView with current employee statuses at the chosen query time.
        // Returns a dictionary of employee Id -> online status for change detection.
        private Dictionary<Guid, bool> RefreshListView()
        {
            DateTimeOffset queryTime = GetQueryTime();
            listViewEmployees.Items.Clear();
            var currentStatuses = new Dictionary<Guid, bool>();

            foreach (var emp in _employees)
            {
                TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(emp.TimeZoneId);
                DateTimeOffset localTime = TimeZoneInfo.ConvertTime(queryTime, tz);
                bool online = _statusService.IsOnline(emp, queryTime);
                currentStatuses[emp.Id] = online;

                var item = new ListViewItem(emp.Name);
                item.SubItems.Add(emp.TimeZoneId);
                item.SubItems.Add(localTime.ToString("HH:mm:ss"));
                item.SubItems.Add($"{emp.WorkStart:HH\\:mm} - {emp.WorkEnd:HH\\:mm}");
                item.SubItems.Add(online ? "Online" : "Offline");
                item.UseItemStyleForSubItems = false;
                item.SubItems[4].ForeColor = online ? Color.Green : Color.Red;
                item.Tag = emp;

                listViewEmployees.Items.Add(item);
            }

            UpdateButtonStates();
            return currentStatuses;
        }

        // Returns the time to use for status evaluation: query picker if active, otherwise now.
        private DateTimeOffset GetQueryTime()
        {
            if (chkUseQueryTime.Checked)
                return new DateTimeOffset(dtpQueryTime.Value, DateTimeOffset.Now.Offset);
            return DateTimeOffset.UtcNow;
        }

        // Timer tick: refresh the current-time label, re-evaluate statuses, and beep on any change.
        // Modified by AI on 06/09/2026. Edit #3. Interval changed to 30 s; sound on status change.
        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = $"Current UTC Time: {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss}";
            if (chkUseQueryTime.Checked)
                return;

            var currentStatuses = RefreshListView();
            if (StatusesChanged(_previousStatuses, currentStatuses))
                SystemSounds.Beep.Play();

            _previousStatuses = currentStatuses;
        }

        // Returns true if any employee's online/offline status differs between the two snapshots.
        private static bool StatusesChanged(Dictionary<Guid, bool> previous, Dictionary<Guid, bool> current)
        {
            if (previous.Count != current.Count)
                return true;

            foreach (var kvp in current)
            {
                if (!previous.TryGetValue(kvp.Key, out bool prev) || prev != kvp.Value)
                    return true;
            }

            return false;
        }

        // Re-evaluates employee statuses when the query time picker changes.
        private void dtpQueryTime_ValueChanged(object sender, EventArgs e)
        {
            if (chkUseQueryTime.Checked)
                RefreshListView();
        }

        private void chkUseQueryTime_CheckedChanged(object sender, EventArgs e)
        {
            dtpQueryTime.Enabled = chkUseQueryTime.Checked;
            RefreshListView();
        }

        // Opens EmployeeForm in add mode and saves the new employee.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new EmployeeForm();
            if (form.ShowDialog(this) == DialogResult.OK && form.Result != null)
            {
                _employees.Add(form.Result);
                _repository.SaveAll(_employees);
                RefreshListView();
            }
        }

        // Opens EmployeeForm pre-populated with the selected employee and saves changes.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listViewEmployees.SelectedItems.Count == 0) return;

            var selected = (Employee)listViewEmployees.SelectedItems[0].Tag!;
            using var form = new EmployeeForm(selected);
            if (form.ShowDialog(this) == DialogResult.OK && form.Result != null)
            {
                int idx = _employees.FindIndex(e => e.Id == selected.Id);
                if (idx >= 0) _employees[idx] = form.Result;
                _repository.SaveAll(_employees);
                RefreshListView();
            }
        }

        // Confirms and deletes the selected employee.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewEmployees.SelectedItems.Count == 0) return;

            var selected = (Employee)listViewEmployees.SelectedItems[0].Tag!;
            var confirm = MessageBox.Show($"Delete employee '{selected.Name}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _employees.RemoveAll(e => e.Id == selected.Id);
                _repository.SaveAll(_employees);
                RefreshListView();
            }
        }

        private void listViewEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = listViewEmployees.SelectedItems.Count > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }
    }
}
