using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaginationUsingSkipAndTakeMethod.Data;
using PaginationUsingSkipAndTakeMethod.Models;

namespace PaginationUsingSkipAndTakeMethod.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext appDbContext;

        public EmployeeController(AppDbContext appContext)
        {
            this.appDbContext = appContext;
        }

        [HttpGet("{page}")]
        public async Task<ActionResult<List<Employee>>> GetEmployees(int page)
        {
            // Implementation for fetching employees with pagination
            var pageResult = 3f;
            var pageCount = Math.Ceiling(appDbContext.Employees.Count() / pageResult);
            var employees = await appDbContext.Employees.Skip((page - 1) * (int)pageResult).Take((int)pageResult).ToListAsync();
            
            var responce = new DTO.ResponceDTO
            {
                pages = (int)pageCount,
                CurrentPage = page,
                Employees = employees
            };
            return Ok(responce);
        }
    }
}

