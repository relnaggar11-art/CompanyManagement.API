namespace CompanyManagement.Api.Settings;

public class SeedUsersSettings
{
    public const string SectionName = "SeedUsers";

    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string EmployeePassword { get; set; } = string.Empty;
}
