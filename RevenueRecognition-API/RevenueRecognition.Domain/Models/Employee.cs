namespace RevenueRecognition.Domain.Models;

public class Employee
{
    public int Id { get; private set; }
    public string Login { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public Employee(string login, string password, string role)
    {
        Login = login;
        Password = password;
        Role = role;
    }

    protected Employee() { }
}