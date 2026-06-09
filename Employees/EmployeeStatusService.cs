namespace TimeZoneTracker.Employees
{
    // Modified by AI on 06/09/2026. Edit #1.
    public class EmployeeStatusService
    {
        // Returns true if the employee is within working hours at the given referenceTime.
        // Modified by AI on 06/09/2026. Edit #1.
        // Employees are only online on weekdays (Monday–Friday); weekends always return false.
        // Uses TimeZoneInfo.ConvertTime to convert referenceTime to the employee's local timezone
        // before comparing against WorkStart/WorkEnd using TimeOnly.
        public bool IsOnline(Employee employee, DateTimeOffset referenceTime)
        {
            TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(employee.TimeZoneId);
            DateTimeOffset localTime = TimeZoneInfo.ConvertTime(referenceTime, tz);

            // Weekend check: Saturday and Sunday are always offline
            if (localTime.DayOfWeek == DayOfWeek.Saturday || localTime.DayOfWeek == DayOfWeek.Sunday)
                return false;

            TimeOnly localTimeOnly = TimeOnly.FromDateTime(localTime.DateTime);
            return localTimeOnly >= employee.WorkStart && localTimeOnly < employee.WorkEnd;
        }
    }
}
