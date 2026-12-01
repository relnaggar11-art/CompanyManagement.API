using CompanyManagement.Api.Data;
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Api.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(decimal? minSalary, decimal? maxSalary)
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .AsQueryable();

        if (minSalary.HasValue)
        {
            query = query.Where(e => e.Salary >= minSalary.Value);
        }

        if (maxSalary.HasValue)
        {
            query = query.Where(e => e.Salary <= maxSalary.Value);
        }

        var employees = await query
            .OrderBy(e => e.Id)
            .ToListAsync();

        return employees.Select(e => e.ToResponseDto()).ToList();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        return employee?.ToResponseDto();
    }

    public async Task<IReadOnlyList<EmployeeResponseDto>> SearchByNameAsync(string? name)
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim();
            query = query.Where(e => e.FullName.Contains(term));
        }

        var employees = await query
            .OrderBy(e => e.Id)
            .ToListAsync();

        return employees.Select(e => e.ToResponseDto()).ToList();
    }

    public async Task<(bool DepartmentExists, IReadOnlyList<EmployeeResponseDto> Employees)> GetByDepartmentIdAsync(int departmentId)
    {
        var departmentExists = await _context.Departments
            .AsNoTracking()
            .AnyAsync(d => d.Id == departmentId);

        if (!departmentExists)
        {
            return (false, Array.Empty<EmployeeResponseDto>());
        }

        var employees = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.DepartmentId == departmentId)
            .OrderBy(e => e.Id)
            .ToListAsync();

        return (true, employees.Select(e => e.ToResponseDto()).ToList());
    }

    public async Task<ServiceResult<EmployeeResponseDto>> CreateAsync(CreateEmployeeDto dto)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId!.Value);

        if (department is null)
        {
            return ServiceResult<EmployeeResponseDto>.Fail(
                StatusCodes.Status400BadRequest,
                "Invalid DepartmentId");
        }

        var normalizedEmail = dto.Email.Trim().ToLower();
        var emailExists = await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Email.ToLower() == normalizedEmail);

        if (emailExists)
        {
            return ServiceResult<EmployeeResponseDto>.Fail(
                StatusCodes.Status409Conflict,
                "An employee with this email already exists.");
        }

        var employee = dto.ToEntity();
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        employee.Department = department;
        return ServiceResult<EmployeeResponseDto>.Ok(
            employee.ToResponseDto(),
            StatusCodes.Status201Created);
    }

    public async Task<ServiceResult<EmployeeResponseDto>> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return ServiceResult<EmployeeResponseDto>.Fail(
                StatusCodes.Status404NotFound,
                $"Employee with id {id} was not found.");
        }

        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId!.Value);

        if (department is null)
        {
            return ServiceResult<EmployeeResponseDto>.Fail(
                StatusCodes.Status400BadRequest,
                "Invalid DepartmentId");
        }

        var normalizedEmail = dto.Email.Trim().ToLower();
        var emailInUse = await _context.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Id != id && e.Email.ToLower() == normalizedEmail);

        if (emailInUse)
        {
            return ServiceResult<EmployeeResponseDto>.Fail(
                StatusCodes.Status409Conflict,
                "An employee with this email already exists.");
        }

        dto.UpdateEntity(employee);
        await _context.SaveChangesAsync();

        employee.Department = department;
        return ServiceResult<EmployeeResponseDto>.Ok(employee.ToResponseDto());
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return ServiceResult.Fail(
                StatusCodes.Status404NotFound,
                $"Employee with id {id} was not found.");
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }
}
