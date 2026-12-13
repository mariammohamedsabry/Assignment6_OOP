// OOP - Assignment 6
// Employee class + HiringDate class + Gender / SecurityPrivileges enums.
// All user input is validated, so no runtime errors can happen from bad input.

class Program
{
    static void Main()
    {
        Employee[] EmpArr;
        EmpArr = new Employee[3];

        // Employee 1 = DBA, Employee 2 = Guest, Employee 3 = Security Officer (full permissions)
        string[] roles = { "DBA", "Guest", "Security Officer (full permissions)" };
        SecurityPrivileges[] levels =
        {
            SecurityPrivileges.DBA,
            SecurityPrivileges.Guest,
            Employee.FullPermissions
        };

        for (int i = 0; i < EmpArr.Length; i++)
        {
            Console.WriteLine($"\n--- Enter data for employee {i + 1}: {roles[i]} ---");
            EmpArr[i] = ReadEmployee(EmpArr, i, levels[i]);
        }

        Console.WriteLine("\n=========== Employees ===========");
        for (int i = 0; i < EmpArr.Length; i++)
        {
            Console.WriteLine($"\nEmployee {i + 1} ({roles[i]}):");
            Console.WriteLine(EmpArr[i]);
        }
    }

    // ---------------------------------------------------------------
    // Input helpers (loop until the user enters valid data)
    // ---------------------------------------------------------------

    static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line == null)   // input stream closed
        {
            Console.WriteLine("\nInput ended. Exiting.");
            Environment.Exit(0);
        }
        return line.Trim();
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadLine(), out int value))
                return value;

            Console.WriteLine("Invalid input. Please enter a whole number.");
        }
    }

    static decimal ReadSalary()
    {
        while (true)
        {
            Console.Write("Salary: ");
            if (decimal.TryParse(ReadLine(), out decimal salary) && salary >= 0)
                return salary;

            Console.WriteLine("Invalid salary. Please enter a number that is not negative.");
        }
    }

    static string ReadName()
    {
        while (true)
        {
            Console.Write("Name: ");
            string name = ReadLine();
            if (name.Length > 0 && name.Length <= 50)
                return name;

            Console.WriteLine("Invalid name. It must not be empty (max 50 characters).");
        }
    }

    static Gender ReadGender()
    {
        while (true)
        {
            Console.Write("Gender (M or F): ");
            string input = ReadLine().ToUpper();
            if (input == "M") return Gender.M;
            if (input == "F") return Gender.F;

            Console.WriteLine("Invalid gender. Only M or F is allowed.");
        }
    }

    static HiringDate ReadHiringDate()
    {
        while (true)
        {
            Console.WriteLine("Hire date:");
            int day = ReadInt("  Day: ");
            int month = ReadInt("  Month: ");
            int year = ReadInt("  Year: ");

            if (HiringDate.IsValid(day, month, year))
                return new HiringDate(day, month, year);

            Console.WriteLine("Invalid hire date (it must be a real date, not in the future). Try again.");
        }
    }

    static int ReadId(Employee[] employees, int filledCount)
    {
        while (true)
        {
            int id = ReadInt("ID: ");
            if (id <= 0)
            {
                Console.WriteLine("Invalid ID. It must be a positive number.");
                continue;
            }

            bool exists = false;
            for (int i = 0; i < filledCount; i++)
            {
                if (employees[i].Id == id) exists = true;
            }

            if (exists)
            {
                Console.WriteLine("This ID is already used by another employee.");
                continue;
            }

            return id;
        }
    }

    static Employee ReadEmployee(Employee[] employees, int filledCount, SecurityPrivileges level)
    {
        int id = ReadId(employees, filledCount);
        string name = ReadName();
        Gender gender = ReadGender();
        decimal salary = ReadSalary();
        HiringDate hireDate = ReadHiringDate();

        return new Employee(id, name, level, salary, hireDate, gender);
    }
}

// ---------------------------------------------------------------
// Enums
// ---------------------------------------------------------------

// Gender is restricted to M or F because an enum can only hold these two values
enum Gender
{
    M,   // Male
    F    // Female
}

// [Flags] lets us combine privileges (e.g. full permissions = all four together)
[Flags]
enum SecurityPrivileges
{
    Guest = 1,
    Developer = 2,
    Secretary = 4,
    DBA = 8
}

// ---------------------------------------------------------------
// HiringDate class
// ---------------------------------------------------------------

class HiringDate
{
    private const int MinYear = 1900;

    private int _day;
    private int _month;
    private int _year;

    // Default constructor: today's date
    public HiringDate()
    {
        DateTime today = DateTime.Today;
        _day = today.Day;
        _month = today.Month;
        _year = today.Year;
    }

    public HiringDate(int day, int month, int year)
    {
        SetDate(day, month, year);
    }

    // Each property checks that the resulting date is a real date.
    // To change more than one part at the same time, use SetDate.
    public int Day
    {
        get { return _day; }
        set { SetDate(value, _month, _year); }
    }

    public int Month
    {
        get { return _month; }
        set { SetDate(_day, value, _year); }
    }

    public int Year
    {
        get { return _year; }
        set { SetDate(_day, _month, value); }
    }

    public void SetDate(int day, int month, int year)
    {
        if (!IsValid(day, month, year))
            throw new ArgumentException("Invalid hire date.");

        _day = day;
        _month = month;
        _year = year;
    }

    // A valid hire date is a real calendar date that is not in the future
    public static bool IsValid(int day, int month, int year)
    {
        if (year < MinYear || year > DateTime.Today.Year) return false;
        if (month < 1 || month > 12) return false;
        if (day < 1 || day > DateTime.DaysInMonth(year, month)) return false;

        return new DateTime(year, month, day) <= DateTime.Today;
    }

    public override string ToString()
    {
        return string.Format("{0:D2}/{1:D2}/{2}", _day, _month, _year);
    }
}

// ---------------------------------------------------------------
// Employee class
// ---------------------------------------------------------------

class Employee
{
    // All four privileges together = full permissions
    public const SecurityPrivileges FullPermissions =
        SecurityPrivileges.Guest | SecurityPrivileges.Developer |
        SecurityPrivileges.Secretary | SecurityPrivileges.DBA;

    private int _id;
    private string _name = "";
    private SecurityPrivileges _securityLevel;
    private decimal _salary;
    private HiringDate _hireDate = new HiringDate();
    private Gender _gender;

    // Default constructor
    public Employee() : this(1, "Unknown", SecurityPrivileges.Guest, 0m, new HiringDate(), Gender.M)
    {
    }

    // Full constructor (it uses the properties, so every value is validated)
    public Employee(int id, string name, SecurityPrivileges securityLevel,
                    decimal salary, HiringDate hireDate, Gender gender)
    {
        Id = id;
        Name = name;
        SecurityLevel = securityLevel;
        Salary = salary;
        HireDate = hireDate;
        Gender = gender;
    }

    public int Id
    {
        get { return _id; }
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Id), "ID must be a positive number.");
            _id = value;
        }
    }

    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name must not be empty.", nameof(Name));
            _name = value.Trim();
        }
    }

    public SecurityPrivileges SecurityLevel
    {
        get { return _securityLevel; }
        set
        {
            // must contain at least one privilege and nothing outside the 4 known privileges
            if (value == 0 || (value & ~FullPermissions) != 0)
                throw new ArgumentException("Invalid security level.", nameof(SecurityLevel));
            _securityLevel = value;
        }
    }

    public decimal Salary
    {
        get { return _salary; }
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Salary), "Salary must not be negative.");
            _salary = value;
        }
    }

    public HiringDate HireDate
    {
        get { return _hireDate; }
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(HireDate));
            _hireDate = value;
        }
    }

    public Gender Gender
    {
        get { return _gender; }
        set
        {
            if (!Enum.IsDefined(typeof(Gender), value))
                throw new ArgumentException("Gender must be M or F.", nameof(Gender));
            _gender = value;
        }
    }

    // Employee data as a string; the salary is shown in currency format ({4:C})
    public override string ToString()
    {
        return string.Format(
            "ID: {0}\nName: {1}\nGender: {2}\nSecurity Level: {3}\nSalary: {4:C}\nHire Date: {5}",
            Id, Name, Gender, SecurityLevel, Salary, HireDate);
    }
}