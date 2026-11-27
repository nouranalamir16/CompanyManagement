using CompanyManagement.Modals;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompanyManagement.DTOs;
using Microsoft.AspNetCore.Authorization;


namespace CompanyManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetAllDepartments()
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Location = d.Location,
                    EmployeesCount = d.Employees.Count()
                })
                .ToListAsync();

            return Ok(departments);
        }
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<DepartmentResponseDto>> GetDepartmentById(int id)
        {
            var department = await _context.Departments
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DepartmentResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Location = d.Location,
                    EmployeesCount = d.Employees.Count()
                })
                .FirstOrDefaultAsync();

            if (department == null)
            {
                return NotFound(new { message = "Department not found" });
            }

            return Ok(department);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DepartmentResponseDto>> CreateDepartment(CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                Description = dto.Description,
                Location = dto.Location,
                CreatedAt = DateTime.UtcNow
            };

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            var departmentDto = new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                Location = department.Location,
                EmployeesCount = 0
            };

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = department.Id },
                departmentDto
            );
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DepartmentResponseDto>> UpdateDepartment(
    int id, CreateDepartmentDto dto)
        {
            var existingDepartment = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (existingDepartment == null)
            {
                return NotFound(new { message = "Department not found" });
            }

            existingDepartment.Name = dto.Name;
            existingDepartment.Description = dto.Description;
            existingDepartment.Location = dto.Location;

            await _context.SaveChangesAsync();

            var departmentDto = new DepartmentResponseDto
            {
                Id = existingDepartment.Id,
                Name = existingDepartment.Name,
                Description = existingDepartment.Description,
                Location = existingDepartment.Location,
                EmployeesCount = await _context.Employees
                    .CountAsync(e => e.DepartmentId == id)
            };

            return Ok(departmentDto);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var existingDepartment = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (existingDepartment == null)
            {
                return NotFound(new { message = "Department not found" });
            }

            if (existingDepartment.Employees.Any())
            {
                return BadRequest(new
                {
                    message = "Cannot delete department with employees"
                });
            }

            _context.Departments.Remove(existingDepartment);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{id:int}/employees")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetDepartmentEmployees(int id)
        {
            var departmentExists = await _context.Departments
                .AnyAsync(d => d.Id == id);

            if (!departmentExists)
            {
                return NotFound(new { message = "Department not found" });
            }

            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.DepartmentId == id)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    DepartmentName = e.Department.Name
                })
                .ToListAsync();

            return Ok(employees);
        }

        [HttpGet("{deptId:int}/employees/{empId:int}")]
        [Authorize]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeInDepartment(
    int deptId, int empId)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .Where(e => e.Id == empId && e.DepartmentId == deptId)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    DepartmentName = e.Department.Name
                })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return NotFound(new { message = "Employee is not found" });
            }

            return Ok(employee);
        }
    }
}
