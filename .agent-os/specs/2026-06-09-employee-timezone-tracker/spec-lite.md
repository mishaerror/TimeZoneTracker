# Spec Summary (Lite)

A WinForms application that lets a manager maintain a roster of employees with their timezones and configurable working hours (default 9 AM–5 PM local, weekdays only), showing live online/offline status on the main dashboard and allowing status checks at any arbitrary date/time. Employee data is persisted locally as JSON using `TimeZoneInfo` for all timezone conversions, with full add/edit/delete support and input validation. The dashboard auto-refreshes every 30 seconds and plays a system beep whenever any employee's status changes.
