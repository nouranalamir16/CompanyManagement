using CompanyManagement.Modals;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompanyManagement.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace CompanyManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllEmployees(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] bool sortDescending = false)
        {
            if (pageNumber < 1 || pageSize < 1)
            {
                return BadRequest("Page number and page size must be greater than 0");
            }

            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .AsQueryable();

            if (sortDescending)
            {
                query = query.OrderByDescending(e => e.Salary);
            }
            else
            {
                query = query.OrderBy(e => e.Salary);
            }

            var emps = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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

            return Ok(emps);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeById(int id)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            var employeeDto = new EmployeeResponseDto
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                DepartmentName = employee.Department.Name
            };

            return Ok(employeeDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeResponseDto>> CreateEmployee(CreateEmployeeDto dto)
        {
            bool isDeptExist = await _context.Departments
                .AnyAsync(d => d.Id == dto.DepartmentId);

            if (!isDeptExist)
            {
                return BadRequest(new { message = "Department does not exist" });
            }

            bool isEmpExist = await _context.Employees
                .AnyAsync(e => e.Email == dto.Email);

            if (isEmpExist)
            {
                return BadRequest(new { message = "Employee with this email already exists" });
            }

            var employee = new Employee
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Salary = dto.Salary,
                HireDate = dto.HireDate,
                DepartmentId = dto.DepartmentId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var employeeDto = await _context.Employees
                .Where(e => e.Id == employee.Id)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    DepartmentName = e.Department.Name
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.Id },
                employeeDto
            );
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            bool isDeptExist = await _context.Departments
                .AnyAsync(d => d.Id == dto.DepartmentId);

            if (!isDeptExist)
            {
                return BadRequest(new { message = "Department does not exist" });
            }

            bool isEmailExist = await _context.Employees
                .AnyAsync(e => e.Email == dto.Email && e.Id != id);

            if (isEmailExist)
            {
                return BadRequest("Email already exists.");
            }

            employee.FullName = dto.FullName;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.HireDate = dto.HireDate;
            employee.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();

            var employeeDto = await _context.Employees
                .Where(e => e.Id == id)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    DepartmentName = e.Department.Name
                })
                .FirstAsync();

            return Ok(employeeDto);
        }


        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var existingEmployee = await _context.Employees.FindAsync(id);

            if (existingEmployee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            _context.Employees.Remove(existingEmployee);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("department/{departmentId:int}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployeesByDepartment(int departmentId)
        {
            bool isDeptExist = await _context.Departments
                .AnyAsync(d => d.Id == departmentId);

            if (!isDeptExist)
            {
                return NotFound("Department not found.");
            }

            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.DepartmentId == departmentId)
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

        [HttpGet("salary/{salary:decimal}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployeesBySalary(decimal salary)
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.Salary >= salary)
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

        [HttpGet("search")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> SearchEmployeesByName(
        [FromQuery] string name)
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Where(e => e.FullName.Contains(name))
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

        [HttpGet("filter")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> FilterEmployees(
    [FromQuery] int? departmentId,
    [FromQuery] decimal? minSalary,
    [FromQuery] decimal? maxSalary)
        {
            var query = _context.Employees
                .AsNoTracking()
                .AsQueryable();

            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (minSalary.HasValue)
            {
                query = query.Where(e => e.Salary >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(e => e.Salary <= maxSalary.Value);
            }

            var employees = await query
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

    }
}
