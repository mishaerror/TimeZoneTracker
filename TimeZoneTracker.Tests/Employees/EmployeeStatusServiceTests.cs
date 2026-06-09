// Modified by AI on 06/09/2026. Edit #1.
using TimeZoneTracker.Employees;

namespace TimeZoneTracker.Tests.Employees
{
    // Modified by AI on 06/09/2026. Edit #1.
    public class EmployeeStatusServiceTests
    {
        private readonly EmployeeStatusService _service = new EmployeeStatusService();

        private static Employee MakeEmployee(string tzId = "UTC",
            TimeOnly? start = null, TimeOnly? end = null) =>
            new Employee
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                TimeZoneId = tzId,
                WorkStart = start ?? new TimeOnly(9, 0),
                WorkEnd = end ?? new TimeOnly(17, 0)
            };

        [Fact]
        public void IsOnline_WhenWithinWorkHours_ReturnsTrue()
        {
            var emp = MakeEmployee();
            // 2024-01-15 is a Monday; 12:00 UTC => 12:00 local (UTC tz)
            var time = new DateTimeOffset(2024, 1, 15, 12, 0, 0, TimeSpan.Zero);
            Assert.True(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_WhenBeforeWorkStart_ReturnsFalse()
        {
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 15, 8, 0, 0, TimeSpan.Zero);
            Assert.False(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_WhenAfterWorkEnd_ReturnsFalse()
        {
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 15, 18, 0, 0, TimeSpan.Zero);
            Assert.False(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_ExactlyAtWorkStart_ReturnsTrue()
        {
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 15, 9, 0, 0, TimeSpan.Zero);
            Assert.True(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_ExactlyAtWorkEnd_ReturnsFalse()
        {
            // WorkEnd is exclusive: at exactly 17:00 the employee is offline
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 15, 17, 0, 0, TimeSpan.Zero);
            Assert.False(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_DstTransition_ConvertsCorrectly()
        {
            // Use Eastern Time — UTC-5 in winter (EST).
            // UTC 14:00 on 2024-01-15 (Monday) = 09:00 EST => exactly at WorkStart => online
            var emp = MakeEmployee(tzId: "Eastern Standard Time");
            var time = new DateTimeOffset(2024, 1, 15, 14, 0, 0, TimeSpan.Zero);
            Assert.True(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_OnSaturday_ReturnsFalse()
        {
            // 2024-01-13 is a Saturday; even within working hours the employee is offline
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 13, 12, 0, 0, TimeSpan.Zero);
            Assert.False(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_OnSunday_ReturnsFalse()
        {
            // 2024-01-14 is a Sunday; even within working hours the employee is offline
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 14, 12, 0, 0, TimeSpan.Zero);
            Assert.False(_service.IsOnline(emp, time));
        }

        [Fact]
        public void IsOnline_OnFridayWithinHours_ReturnsTrue()
        {
            // 2024-01-19 is a Friday — last weekday before the weekend
            var emp = MakeEmployee();
            var time = new DateTimeOffset(2024, 1, 19, 12, 0, 0, TimeSpan.Zero);
            Assert.True(_service.IsOnline(emp, time));
        }
    }
}
