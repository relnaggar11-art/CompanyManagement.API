using CompanyManagement.Api.DTOs;

namespace CompanyManagement.Api.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(decimal? minSalary, decimal? maxSalary);
    Task<EmployeeResponseDto?> GetByIdAsync(int id);
    Task<IReadOnlyList<EmployeeResponseDto>> SearchByNameAsync(string? name);
    Task<(bool DepartmentExists, IReadOnlyList<EmployeeResponseDto> Employees)> GetByDepartmentIdAsync(int departmentId);
    Task<ServiceResult<EmployeeResponseDto>> CreateAsync(CreateEmployeeDto dto);
    Task<ServiceResult<EmployeeResponseDto>> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
