using Microsoft.Playwright;
using OrangeHrmTests.Pages;
using Reqnroll;

namespace OrangeHrmTests.Support;

/// <summary>
/// State shared between step classes within one scenario. Reqnroll's context injection creates
/// a fresh instance per scenario and passes it to every binding class that takes it in its constructor.
/// </summary>
public class ScenarioState
{
    public IPage Page { get; set; } = null!;
    public LoginPage? Login { get; set; }

    /// <summary>Whatever signed-in page is current (dashboard, list, form).</summary>
    public AppPage? App { get; set; }

    private EmployeeListPage? _employees;
    private AddEmployeePage? _addEmployee;
    private PersonalDetailsPage? _personalDetails;
    private UsersPage? _users;

    public EmployeeListPage? Employees { get => _employees; set { _employees = value; App = value; } }
    public AddEmployeePage? AddEmployee { get => _addEmployee; set { _addEmployee = value; App = value; } }
    public PersonalDetailsPage? PersonalDetails { get => _personalDetails; set { _personalDetails = value; App = value; } }
    public UsersPage? Users { get => _users; set { _users = value; App = value; } }
    private DirectoryPage? _directory;
    private LeaveListPage? _leaveList;
    public DirectoryPage? Directory { get => _directory; set { _directory = value; App = value; } }
    public LeaveListPage? LeaveList { get => _leaveList; set { _leaveList = value; App = value; } }

    /// <summary>The employee created in this scenario, if any.</summary>
    public string? NewEmployeeId { get; set; }
    public string? NewFirstName { get; set; }
    public string? NewLastName { get; set; }

    /// <summary>Messages from every JS alert raised during the scenario, most recent last.</summary>
    public List<string> Alerts { get; } = new();

    public LoginPage RequireLogin() => Login ?? throw new InvalidOperationException("The login page is not open.");
    public AppPage RequireApp() => App ?? throw new InvalidOperationException("Not signed in.");
    public EmployeeListPage RequireEmployees() => Employees ?? throw new InvalidOperationException("The employee list is not open.");
    public AddEmployeePage RequireAddEmployee() => AddEmployee ?? throw new InvalidOperationException("The add employee form is not open.");
    public PersonalDetailsPage RequirePersonalDetails() => PersonalDetails ?? throw new InvalidOperationException("No personal details page is open.");
    public UsersPage RequireUsers() => Users ?? throw new InvalidOperationException("The system users list is not open.");
    public DirectoryPage RequireDirectory() => Directory ?? throw new InvalidOperationException("The directory is not open.");
    public LeaveListPage RequireLeaveList() => LeaveList ?? throw new InvalidOperationException("The leave list is not open.");
    public string RequireNewEmployeeId() => NewEmployeeId ?? throw new InvalidOperationException("No employee has been added in this scenario.");

    /// <summary>Single-column table: Reqnroll treats the first row as a header, so include it.</summary>
    public static List<string> Column(DataTable table)
    {
        var list = new List<string> { table.Header.First() };
        list.AddRange(table.Rows.Select(r => r[0]));
        return list;
    }
}
