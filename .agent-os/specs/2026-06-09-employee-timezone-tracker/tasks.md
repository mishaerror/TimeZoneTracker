# Spec Tasks

## Tasks

- [x] 1. Create the `Employee` data model and feature folder structure
  - [x] 1.1 Create `Employees/` feature folder
  - [x] 1.2 Create `Employees/Employee.cs` with `Id` (Guid), `Name` (string), `TimeZoneId` (string), `WorkStart` (TimeOnly, default 09:00), `WorkEnd` (TimeOnly, default 17:00)
  - [x] 1.3 Add AI attribution comment to the class

- [x] 2. Implement `EmployeeStatusService` with full unit test coverage
  - [x] 2.1 Write unit tests in `TimeZoneTracker.Tests/Employees/EmployeeStatusServiceTests.cs` covering: online within hours, offline before start, offline after end, exactly at WorkStart (online), exactly at WorkEnd (offline), DST transition edge case
  - [x] 2.2 Create `Employees/EmployeeStatusService.cs` — `IsOnline(Employee employee, DateTimeOffset referenceTime)` using `TimeZoneInfo.ConvertTime` and `TimeOnly` comparison
  - [x] 2.3 Verify all status service unit tests pass

- [x] 3. Implement `EmployeeRepository` with full unit test coverage
  - [x] 3.1 Write unit tests in `TimeZoneTracker.Tests/Employees/EmployeeRepositoryTests.cs` covering: save and reload round-trip, missing file returns empty list, malformed JSON returns empty list and does not throw
  - [x] 3.2 Create `Employees/EmployeeRepository.cs` — `LoadAll()` and `SaveAll(IList<Employee>)` using `System.Text.Json`; file path `%APPDATA%\TimeZoneTracker\employees.json`; atomic write (temp file + replace); catch `IOException` and `JsonException`
  - [x] 3.3 Verify all repository unit tests pass

- [x] 4. Build the `EmployeeForm` Add/Edit dialog
  - [x] 4.1 Create `Employees/EmployeeForm.cs` (partial class) and `Employees/EmployeeForm.Designer.cs` with controls: Name TextBox, Timezone ComboBox (populated from `TimeZoneInfo.GetSystemTimeZones()`), Work Start DateTimePicker (time format), Work End DateTimePicker (time format), OK and Cancel buttons
  - [x] 4.2 Implement validation on OK: non-empty name, WorkEnd > WorkStart; show `MessageBox` on failure; only close with `DialogResult.OK` when valid
  - [x] 4.3 Implement pre-population of all fields when editing an existing employee
  - [x] 4.4 Add AI attribution comments to all created/modified methods

- [x] 5. Build the main dashboard (`Form1`)
  - [x] 5.1 Add controls to `Form1.cs`: current-time label, employee `ListView` (Name, Timezone, Local Time, Working Hours, Status columns), `DateTimePicker` for arbitrary-time query, Add/Edit/Delete buttons
  - [x] 5.2 Implement `System.Windows.Forms.Timer` (5-second interval) to refresh the current-time label and re-evaluate employee statuses
  - [x] 5.3 Implement `DateTimePicker` value-changed handler to re-evaluate employee statuses at the chosen time
  - [x] 5.4 Color-code the Status column: green for Online, red for Offline
  - [x] 5.5 Wire Add button → open `EmployeeForm` in add mode → save → refresh list
  - [x] 5.6 Wire Edit button → open `EmployeeForm` pre-populated → save → refresh list; disable button when no selection
  - [x] 5.7 Wire Delete button → show confirmation `MessageBox` → remove employee → save → refresh list; disable button when no selection
  - [x] 5.8 Load employees from `EmployeeRepository` on `Form1_Load`; show non-fatal warning if any records were skipped due to invalid timezone IDs

- [x] 6. Create the test project and integration tests
  - [x] 6.1 Create `TimeZoneTracker.Tests/TimeZoneTracker.Tests.csproj` (net10.0-windows, xUnit, referencing main project); add to `TimeZoneTracker.slnx`
  - [x] 6.2 Write integration tests in `TimeZoneTracker.Tests/Employees/EmployeeWorkflowTests.cs`: add employee → save → reload → assert present; edit employee → save → reload → assert updated; delete employee → save → reload → assert absent
  - [x] 6.3 Run `dotnet test` and verify all unit and integration tests pass with zero failures
  - [x] 6.4 Run `dotnet build` and confirm zero errors and zero warnings

- [x] 7. Weekday-only online status
  - [x] 7.1 Update `EmployeeStatusService.IsOnline` to return `false` when the employee's local day is Saturday or Sunday
  - [x] 7.2 Add unit tests: `IsOnline_OnSaturday_ReturnsFalse`, `IsOnline_OnSunday_ReturnsFalse`, `IsOnline_OnFridayWithinHours_ReturnsTrue`
  - [x] 7.3 Verify all tests pass

- [x] 8. 30-second auto-refresh with sound on status change
  - [x] 8.1 Change `timerRefresh.Interval` from 5 000 ms to 30 000 ms in `Dashboard.Designer.cs`
  - [x] 8.2 Track previous online/offline statuses per employee in `Dashboard.cs` (`Dictionary<Guid, bool> _previousStatuses`)
  - [x] 8.3 In `timerRefresh_Tick`: after refreshing the list, compare current statuses to previous; call `SystemSounds.Beep.Play()` if any status changed; update `_previousStatuses`
  - [x] 8.4 Add `using System.Media;` to `Dashboard.cs`
  - [x] 8.5 Verify build succeeds and all tests still pass

