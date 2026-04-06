using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystemAPI.Models;

namespace StudentManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StdDataBaseContext _dataBaseContext;

        public StudentController(StdDataBaseContext dataBaseContext)
        {
            this._dataBaseContext = dataBaseContext;
        }

        [HttpGet("GetAllStudent")]
        public async Task<ActionResult<List<Stdtable>>> GetAllStudent()
        {
            var Std = await _dataBaseContext.Stdtables.ToListAsync();
            return Ok(Std);

        }

        [HttpGet("GetAllStdId/{Id}")]

        public async Task<ActionResult<Stdtable>> GetAllStdId(int Id)
        {
            var emp = await _dataBaseContext.Stdtables.FindAsync(Id);
            if (emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost("AddStd")]
        public async Task<ActionResult<Stdtable>> Addstd(Stdtable std)
        {
            await _dataBaseContext.Stdtables.AddAsync(std);
            await _dataBaseContext.SaveChangesAsync();
            return Ok();
        }


        [HttpPut("UpadteStd/{Id}")]
        public async Task<ActionResult<Stdtable>> Upadtestd(int Id, Stdtable std)
        {
            if (Id != std.Id)
            {
                return BadRequest();
            }
            _dataBaseContext.Entry(std).State = EntityState.Modified;
            await _dataBaseContext.SaveChangesAsync();
            return Ok(std);
        }

        [HttpDelete("DeleteStd/{Id}")]
        public async Task<ActionResult<Stdtable>> DeleteEmp(int Id)
        {
            var std = await _dataBaseContext.Stdtables.FindAsync(Id);
            if (std == null)
            {
                return NotFound();
            }
            _dataBaseContext.Stdtables.Remove(std);
            await _dataBaseContext.SaveChangesAsync();
            return Ok();
        }
    }
}
