using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;

namespace CompanyManagement.Api.Mappings;

public static class EmployeeMappings
{
    public static EmployeeResponseDto ToResponseDto(this Employee employee)
    {
        return new EmployeeResponseDto
        {
            Id = employee.Id,
            FullName = employee.FullName,
            Email = employee.Email,
            Salary = employee.Salary,
            HireDate = employee.HireDate,
            DepartmentName = employee.Department?.Name ?? string.Empty
        };
    }

    public static Employee ToEntity(this CreateEmployeeDto dto)
    {
        return new Employee
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Salary = dto.Salary!.Value,
            HireDate = dto.HireDate!.Value,
            DepartmentId = dto.DepartmentId!.Value
        };
    }

    public static void UpdateEntity(this UpdateEmployeeDto dto, Employee employee)
    {
        employee.FullName = dto.FullName.Trim();
        employee.Email = dto.Email.Trim();
        employee.Salary = dto.Salary!.Value;
        employee.HireDate = dto.HireDate!.Value;
        employee.DepartmentId = dto.DepartmentId!.Value;
    }
}
