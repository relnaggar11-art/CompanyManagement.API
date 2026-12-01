using CompanyManagement.Api.Data;
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Api.Services;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new
            {
                Department = d,
                EmployeesCount = d.Employees.Count()
            })
            .ToListAsync();

        return departments
            .Select(x => x.Department.ToResponseDto(x.EmployeesCount))
            .ToList();
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new
            {
                Department = d,
                EmployeesCount = d.Employees.Count()
            })
            .FirstOrDefaultAsync();

        return department is null
            ? null
            : department.Department.ToResponseDto(department.EmployeesCount);
    }

    public async Task<ServiceResult<DepartmentResponseDto>> CreateAsync(CreateDepartmentDto dto)
    {
        var department = dto.ToEntity();

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return ServiceResult<DepartmentResponseDto>.Ok(
            department.ToResponseDto(0),
            StatusCodes.Status201Created);
    }

    public async Task<ServiceResult<DepartmentResponseDto>> UpdateAsync(int id, CreateDepartmentDto dto)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department is null)
        {
            return ServiceResult<DepartmentResponseDto>.Fail(
                StatusCodes.Status404NotFound,
                $"Department with id {id} was not found.");
        }

        dto.UpdateEntity(department);
        await _context.SaveChangesAsync();

        var employeesCount = await _context.Employees
            .AsNoTracking()
            .CountAsync(e => e.DepartmentId == id);

        return ServiceResult<DepartmentResponseDto>.Ok(department.ToResponseDto(employeesCount));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department is null)
        {
            return ServiceResult.Fail(
                StatusCodes.Status404NotFound,
                $"Department with id {id} was not found.");
        }

        var hasEmployees = await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.DepartmentId == id);

        if (hasEmployees)
        {
            return ServiceResult.Fail(
                StatusCodes.Status409Conflict,
                "Cannot delete department because it still has assigned employees.");
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }
}
