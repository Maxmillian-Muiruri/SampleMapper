using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleMapper.Data;
using SampleMapper.DTOs;
using SampleMapper.Models;

namespace SampleMapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext appDbContext;
        private readonly IMapper mapper;

        public EmployeeController(AppDbContext appDbContext, IMapper mapper)
        { 
            this.appDbContext = appDbContext;
            this.mapper = mapper;
        }

        [HttpGet]

        public async Task<ActionResult<List<ResponceDTO>>> GetEmployees()
        {
            var employees = await appDbContext.Employees.ToListAsync();
            return Ok(employees.Select(mapper.Map<ResponceDTO>));
        }

        [HttpPost]
        public async Task<ActionResult<List<ResponceDTO>>> AddEmployees(RequestDTO newEmployee)
        {
            var employee = mapper.Map<Employee>(newEmployee);
            appDbContext.Employees.Add(employee);
            await appDbContext.SaveChangesAsync();

            var employees = await appDbContext.Employees.ToListAsync();
            return Ok(employees.Select(mapper.Map<ResponceDTO>));

        }
    }
}
