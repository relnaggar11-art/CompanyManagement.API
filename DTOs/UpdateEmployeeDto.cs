using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Api.DTOs;

public class UpdateEmployeeDto
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be greater than 0.")]
    public decimal? Salary { get; set; }

    [Required]
    public DateTime? HireDate { get; set; }

    [Required]
    public int? DepartmentId { get; set; }
}
