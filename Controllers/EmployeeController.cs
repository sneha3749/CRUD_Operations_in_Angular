using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _repository;

        public EmployeeController(EmployeeRepository repository)
        {
            _repository = repository;
        }

         [HttpGet]
            public ActionResult<IEnumerable<Employee> >Get()
            {
                var employee = _repository.getallEmployees();
                return Ok(employee);
            }
        // ADD
        [HttpPost]
        public void Post(Employee e)
        {
            _repository.addEmployee(e);
        }

        /*
        
        [HttpPost]
        public IActionResult Post(Employee e)
        {
            bool added = _repository.addEmployee(e);
            if (added)
                return Ok(new { message = "Employee added successfully!" });
            else
                return BadRequest(new { message = "Failed to add employee!" });
        }
        */
        

        // ✅ PUT: api/Employee/1
        [HttpPut("{id}")]
        public IActionResult updateEmployee(int id, [FromBody] Employee e)
        {
            if (e == null)
                return BadRequest("Employee data is missing");

            if (id != e.eid)
                return BadRequest("Employee ID mismatch");

            _repository.updateEmployee(e);
            return Ok(new { message = "Updated Successfully" });

        }

        // ================== DELETE EMPLOYEE ==================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _repository.deleteEmployee(id);
            if (deleted)
                return Ok(new { message = "Employee deleted successfully!" });
            else
                return NotFound(new { message = "Employee not found or could not be deleted." });
        }
    }
}
