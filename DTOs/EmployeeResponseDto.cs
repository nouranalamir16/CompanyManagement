namespace CompanyManagement.DTOs
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}