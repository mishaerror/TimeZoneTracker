# Spec Requirements Document

> Spec: Employee Timezone Tracker
> Created: 2026-06-09
> Status: Planning

## Overview

Build a WinForms application that allows a manager to maintain a list of employees with their timezones and configurable working hours, and instantly see which employees are currently online or offline based on their local time. The application persists employee data between sessions and supports checking online status against any arbitrary point in time, not just now.

## User Stories

### Viewing Employee Online Status

As a manager, I want to see a live list of all employees with their current online/offline status, so that I know at a glance who is reachable right now without doing timezone math myself.

The manager opens the application and sees a dashboard showing the current time (in their local timezone), a list of all employees, each employee's local time and timezone, and a clearly visible online/offline indicator. The status updates automatically every 30 seconds and reflects each employee's configured working hours (default 9 AM–5 PM local, overridable per employee). Employees are only ever online on weekdays (Monday–Friday); on Saturday and Sunday every employee shows as Offline regardless of hours. When the automatic refresh detects that any employee's status has changed since the previous refresh, the application plays a system beep to alert the manager.

### Managing Employees

As a manager, I want to add, edit, and remove employees from the list including their timezone and working hours, so that the roster stays accurate as the team changes.

The manager can open an Add/Edit form, enter the employee's name, select their timezone from a dropdown populated by `TimeZoneInfo.GetSystemTimeZones()`, and optionally override the default start/end working hours. Saving persists the data immediately. The manager can also select an employee in the list and delete them.

### Checking Status at a Specific Time

As a manager, I want to check whether a specific employee will be online at a future (or past) date and time I choose, so that I can plan meetings or messages in advance.

The manager selects an employee (or all employees), picks a date and time via a date/time picker control, and the application shows each employee's projected online/offline status at that chosen moment.

## Spec Scope

1. **Employee List View** - Main form displaying current time, all employees, their local times, timezones, and live online/offline status indicators.
2. **Add / Edit Employee Form** - Modal dialog for creating or updating an employee's name, timezone (TimeZoneInfo), and working-hours window (start time, end time).
3. **Employee Deletion** - Ability to remove an employee from the list with a confirmation prompt.
4. **Arbitrary-Time Status Check** - UI control (date/time picker) on the main form that lets the manager query all employees' statuses at a chosen point in time.
5. **Data Persistence** - Employee records (name, timezone ID, working hours) saved to a local JSON file and loaded on startup.
6. **Input Validation & Error Handling** - Guard against invalid timezone selections, end-time before start-time, empty names, and malformed/missing data file on load.
7. **Weekday-Only Online Status** - Employees are always Offline on Saturday and Sunday in their local timezone, regardless of their configured working hours.
8. **30-Second Auto-Refresh with Sound Alert** - The dashboard refreshes automatically every 30 seconds; a system beep plays whenever any employee's online/offline status changes between refreshes.

## Out of Scope

- Authentication or multi-user support
- Cloud sync or remote data storage
- Real-time chat or messaging integration
- Calendar integrations (Outlook, Google Calendar, etc.)
- Notifications or alerts when an employee comes online
- Mobile or web variants of the UI
- Support for split shifts or multiple working-hour windows per employee per day

## Expected Deliverable

1. A runnable WinForms application where the main form displays all employees with correct online/offline status based on current time and their local working hours (weekdays only), refreshing automatically every 30 seconds.
2. An Add/Edit dialog that correctly saves timezone and custom working hours, with validation errors shown to the user for invalid input.
3. A date/time picker on the main form that, when changed, re-evaluates and displays the projected online/offline status for all employees at the selected moment.
4. Employee data is persisted to a JSON file and correctly restored when the application is restarted.
5. Unit and integration tests that validate the online/offline determination logic (including weekday enforcement), CRUD operations, and data persistence.
6. A system beep plays on every auto-refresh cycle where at least one employee's status has changed.
