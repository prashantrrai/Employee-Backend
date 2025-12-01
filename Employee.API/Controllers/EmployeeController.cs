using Employee.API.Data;
using Employee.API.Models.DTOs;
using Employee.API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _dbcontext;
        public EmployeeController(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var employees = await _dbcontext.Employees.ToListAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal Server Error");
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeDto request)
        {
            try
            {
                var existingEmployee = await _dbcontext.Employees.Where(e => e.Email == request.Email || e.EmployeeCode == request.EmployeeCode).FirstOrDefaultAsync();

                if (existingEmployee != null)
                {
                    return BadRequest("An employee already exists.");
                }

                var newEmployee = new EmployeeMaster
                {
                    EmployeeCode = request.EmployeeCode,
                    FirstName = request.FirstName,
                    MiddleName = request.MiddleName,
                    LastName = request.LastName,
                    Designation = request.Designation,
                    Department = request.Department,
                    DateOfBirth = request.DateOfBirth,
                    Gender = request.Gender,
                    Email = request.Email,
                    Phone = request.Phone,
                    CreatedAt = DateTime.UtcNow,
                };

                _dbcontext.Employees.Add(newEmployee);
                await _dbcontext.SaveChangesAsync();

                return Ok(newEmployee);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeDto request)
        {
            try
            {
                var employee = await _dbcontext.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound("Employee not found.");
                }

                employee.EmployeeCode = request.EmployeeCode;
                employee.FirstName = request.FirstName;
                employee.MiddleName = request.MiddleName;
                employee.LastName = request.LastName;
                employee.Designation = request.Designation;
                employee.Department = request.Department;
                employee.DateOfBirth = request.DateOfBirth;
                employee.Gender = request.Gender;
                employee.Email = request.Email;
                employee.Phone = request.Phone;
                employee.UpdatedAt = DateTime.UtcNow;

                await _dbcontext.SaveChangesAsync();

                return Ok(employee);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var employee = await _dbcontext.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound("Employee not found.");
                }

                _dbcontext.Employees.Remove(employee);

                await _dbcontext.SaveChangesAsync();

                return Ok(new { message = "Employee deleted successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
