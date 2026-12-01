using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;
using CompanyManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<EmployeeResponseDto>>> GetAll(
        [FromQuery] decimal? minSalary,
        [FromQuery] decimal? maxSalary)
    {
        var employees = await _employeeService.GetAllAsync(minSalary, maxSalary);
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<EmployeeResponseDto>> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound(new { message = $"Employee with id {id} was not found." });
        }

        return Ok(employee);
    }

    [HttpGet("search")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<EmployeeResponseDto>>> Search([FromQuery] string? name)
    {
        var employees = await _employeeService.SearchByNameAsync(name);
        return Ok(employees);
    }

    [HttpGet("department/{departmentId:int}")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<EmployeeResponseDto>>> GetByDepartment(int departmentId)
    {
        var (departmentExists, employees) = await _employeeService.GetByDepartmentIdAsync(departmentId);
        if (!departmentExists)
        {
            return NotFound(new { message = $"Department with id {departmentId} was not found." });
        }

        return Ok(employees);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EmployeeResponseDto>> Create([FromBody] CreateEmployeeDto dto)
    {
        var result = await _employeeService.CreateAsync(dto);
        if (!result.Succeeded)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EmployeeResponseDto>> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _employeeService.UpdateAsync(id, dto);
        if (!result.Succeeded)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _employeeService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return NoContent();
    }
}
