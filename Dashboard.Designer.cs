namespace TimeZoneTracker
{
    // Modified by AI on 06/09/2026. Edit #3.
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.ListView listViewEmployees;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colTimezone;
        private System.Windows.Forms.ColumnHeader colLocalTime;
        private System.Windows.Forms.ColumnHeader colWorkingHours;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.CheckBox chkUseQueryTime;
        private System.Windows.Forms.DateTimePicker dtpQueryTime;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Timer timerRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblCurrentTime = new System.Windows.Forms.Label();
            listViewEmployees = new System.Windows.Forms.ListView();
            colName = new System.Windows.Forms.ColumnHeader();
            colTimezone = new System.Windows.Forms.ColumnHeader();
            colLocalTime = new System.Windows.Forms.ColumnHeader();
            colWorkingHours = new System.Windows.Forms.ColumnHeader();
            colStatus = new System.Windows.Forms.ColumnHeader();
            chkUseQueryTime = new System.Windows.Forms.CheckBox();
            dtpQueryTime = new System.Windows.Forms.DateTimePicker();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            timerRefresh = new System.Windows.Forms.Timer(components);

            SuspendLayout();

            // lblCurrentTime
            lblCurrentTime.AutoSize = true;
            lblCurrentTime.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblCurrentTime.Location = new System.Drawing.Point(12, 12);
            lblCurrentTime.Text = "Current UTC Time: --";

            // listViewEmployees
            listViewEmployees.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                colName, colTimezone, colLocalTime, colWorkingHours, colStatus });
            listViewEmployees.FullRowSelect = true;
            listViewEmployees.GridLines = true;
            listViewEmployees.Location = new System.Drawing.Point(12, 40);
            listViewEmployees.MultiSelect = false;
            listViewEmployees.Size = new System.Drawing.Size(860, 320);
            listViewEmployees.View = System.Windows.Forms.View.Details;
            listViewEmployees.SelectedIndexChanged += new System.EventHandler(listViewEmployees_SelectedIndexChanged);

            // colName
            colName.Text = "Name";
            colName.Width = 160;

            // colTimezone
            colTimezone.Text = "Timezone";
            colTimezone.Width = 220;

            // colLocalTime
            colLocalTime.Text = "Local Time";
            colLocalTime.Width = 100;

            // colWorkingHours
            colWorkingHours.Text = "Working Hours";
            colWorkingHours.Width = 130;

            // colStatus
            colStatus.Text = "Status";
            colStatus.Width = 80;

            // chkUseQueryTime
            chkUseQueryTime.AutoSize = true;
            chkUseQueryTime.Location = new System.Drawing.Point(12, 375);
            chkUseQueryTime.Text = "Query at specific time:";
            chkUseQueryTime.CheckedChanged += new System.EventHandler(chkUseQueryTime_CheckedChanged);

            // dtpQueryTime
            dtpQueryTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpQueryTime.Enabled = false;
            dtpQueryTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpQueryTime.Location = new System.Drawing.Point(185, 372);
            dtpQueryTime.Size = new System.Drawing.Size(200, 23);
            dtpQueryTime.ValueChanged += new System.EventHandler(dtpQueryTime_ValueChanged);

            // btnAdd
            btnAdd.Location = new System.Drawing.Point(12, 410);
            btnAdd.Size = new System.Drawing.Size(80, 28);
            btnAdd.Text = "Add";
            btnAdd.Click += new System.EventHandler(btnAdd_Click);

            // btnEdit
            btnEdit.Enabled = false;
            btnEdit.Location = new System.Drawing.Point(102, 410);
            btnEdit.Size = new System.Drawing.Size(80, 28);
            btnEdit.Text = "Edit";
            btnEdit.Click += new System.EventHandler(btnEdit_Click);

            // btnDelete
            btnDelete.Enabled = false;
            btnDelete.Location = new System.Drawing.Point(192, 410);
            btnDelete.Size = new System.Drawing.Size(80, 28);
            btnDelete.Text = "Delete";
            btnDelete.Click += new System.EventHandler(btnDelete_Click);

            // timerRefresh
            // Modified by AI on 06/09/2026. Edit #3. Interval changed from 5 s to 30 s.
            timerRefresh.Interval = 30000;
            timerRefresh.Tick += new System.EventHandler(timerRefresh_Tick);

            // Dashboard
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(886, 453);
            Controls.Add(lblCurrentTime);
            Controls.Add(listViewEmployees);
            Controls.Add(chkUseQueryTime);
            Controls.Add(dtpQueryTime);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Text = "TimeZoneTracker";
            Load += new System.EventHandler(Dashboard_Load);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}

