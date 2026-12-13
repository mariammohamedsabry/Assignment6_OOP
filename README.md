# OOP - Assignment 6

## Code
Everything is in `Assignment2_OOP/Program.cs`.

## Design
- **`Gender` enum (`M`, `F`):** restricts the gender to only M or F.
- **`SecurityPrivileges` enum (`Guest`, `Developer`, `Secretary`, `DBA`):** marked with `[Flags]`, so privileges can be combined. Full permissions = all four together.
- **`HiringDate` class:** fields for day, month and year, exposed as properties. It only accepts a real calendar date that is not in the future. `SetDate` changes the three parts together.
- **`Employee` class:** ID, Name, SecurityLevel, Salary, HireDate and Gender, all as properties with validation. It has a default constructor and a full constructor.
- **`ToString()`** is overridden and uses `string.Format`; the salary is shown in currency format (`{4:C}`), using the currency of the computer's region settings.

## Main program
- `Employee[] EmpArr` holds three employees: a **DBA**, a **Guest**, and a **Security Officer** with full permissions.
- The data of each employee is entered by the user, then all employees are printed.

## No runtime errors
Every input is read with `TryParse` inside a loop until it is valid:
- ID: a positive whole number, not used by another employee.
- Name: not empty.
- Gender: only M or F.
- Salary: a number that is not negative.
- Hire date: a real date, not in the future.