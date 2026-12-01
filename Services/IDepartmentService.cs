using CompanyManagement.Api.DTOs;

namespace CompanyManagement.Api.Services;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto?> GetByIdAsync(int id);
    Task<ServiceResult<DepartmentResponseDto>> CreateAsync(CreateDepartmentDto dto);
    Task<ServiceResult<DepartmentResponseDto>> UpdateAsync(int id, CreateDepartmentDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
