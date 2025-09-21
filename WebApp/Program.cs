using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async (HttpContext context) =>
{
    if (context.Request.Method == "GET")
    {
        if (context.Request.Path.StartsWithSegments("/"))
        {
            await context.Response.WriteAsync($"The method is: {context.Request.Method}\r\n");
            await context.Response.WriteAsync($"The Url is: {context.Request.Path}\r\n");

            await context.Response.WriteAsync($"\r\nHeaders:\r\n");
            foreach (var key in context.Request.Headers.Keys)
            {
                await context.Response.WriteAsync($"{key}: {context.Request.Headers[key]}\r\n");
            }
        }
        else if (context.Request.Path.StartsWithSegments("/employees"))
        {
            var employees = EmployeeRepository.GetAllEmployees();
            foreach (var employee in employees)
            {
                await context.Response.WriteAsync($"Id: {employee.Id}, Name: {employee.Name}, Position: {employee.Position}, Salary: {employee.Salary}\r\n");
            }
        }
    }
    else if (context.Request.Method == "POST")
    {
        if (context.Request.Path.StartsWithSegments("/employees"))
        {
            using var reader = new StreamReader(context.Request.Body);
            var body = await reader.ReadToEndAsync();
            var employee = JsonSerializer.Deserialize<Employee>(body);

            EmployeeRepository.AddEmployee(employee);
        }
    }
    else if (context.Request.Method == "PUT")
    {
        if (context.Request.Path.StartsWithSegments("/employees"))
        {
            using var reader = new StreamReader(context.Request.Body);
            var body = await reader.ReadToEndAsync();
            var employee = JsonSerializer.Deserialize<Employee>(body);

            var result = EmployeeRepository.UpdateEmployee(employee);
            if (result)
            {
                await context.Response.WriteAsync($"Employee with Id {employee?.Id} updated successfully.\r\n");
            }
            else
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync($"Employee with Id {employee?.Id} not found.\r\n");
            }
        }
    }
    else if (context.Request.Method == "DELETE")
    {
        if (context.Request.Path.StartsWithSegments("/employees"))
        {
            if (context.Request.Query.ContainsKey("id"))
            {
                var id = context.Request.Query["id"];
                if (int.TryParse(id, out int empId))
                {
                    var result = EmployeeRepository.DeleteEmployee(empId);
                    if (result)
                    {
                        await context.Response.WriteAsync($"Employee with Id {empId} deleted successfully.\r\n");
                    } 
                    else
                    {
                        await context.Response.WriteAsync($"Employee with Id {empId} not found.\r\n");
                    }
                }
            }
        }
    }
});

app.Run();

static class EmployeeRepository
{
    private static List<Employee> employees = new List<Employee>
    {
        new Employee(1, "Alice", "Developer", 60000),
        new Employee(2, "Bob", "Manager", 80000),
        new Employee(3, "Charlie", "Designer", 55000)
    };

    public static List<Employee> GetAllEmployees() => employees;
    
    public static void AddEmployee (Employee? employee)
    {
        if (employee is not null)
        {
            employees.Add(employee);
        }
    }

    public static bool UpdateEmployee(Employee? employee)
    {
        if (employee is not null)
        {
            var emp = employees.FirstOrDefault(x=> x.Id == employee.Id);
            if (emp is not null)
            {
                emp.Name = employee.Name;
                emp.Position = employee.Position;
                emp.Salary = employee.Salary;
                return true;
            }
        }
        return false;
    }

    public static bool DeleteEmployee(int id)
    {
        var emp = employees.FirstOrDefault(x => x.Id == id);
        if (emp is not null)
        {
            employees.Remove(emp);
            return true;
        }
        return false;
    }
}

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }    
    public double Salary { get; set; }
    public Employee(int id, string name, string position, double salary)
    {
        Id = id;
        Name = name;
        Position = position;
        Salary = salary;
    }
}
