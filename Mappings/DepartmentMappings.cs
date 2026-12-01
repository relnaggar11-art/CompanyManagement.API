using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;

namespace CompanyManagement.Api.Mappings;

public static class DepartmentMappings
{
    public static DepartmentResponseDto ToResponseDto(this Department department, int? employeesCount = null)
    {
        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            Location = department.Location,
            EmployeesCount = employeesCount ?? department.Employees.Count
        };
    }

    public static Department ToEntity(this CreateDepartmentDto dto)
    {
        return new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Location = dto.Location?.Trim()
        };
    }

    public static void UpdateEntity(this CreateDepartmentDto dto, Department department)
    {
        department.Name = dto.Name.Trim();
        department.Description = dto.Description?.Trim();
        department.Location = dto.Location?.Trim();
    }
}
