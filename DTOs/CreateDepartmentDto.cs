using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.DTOs
{
    public class CreateDepartmentDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;
    }
}