using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnleaveApi.Model;
using OnleaveApi.Services;

namespace OnleaveApi.Controllers
{
    
    
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly IRecordServces servces;
        public LeaveController(IRecordServces recordService) 
        {
            servces = recordService;
        }


        [HttpGet]
        public IActionResult GetLeaves()
        {
            return Ok(servces.GetLeaves());
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetLeaveByID(int id)
        {
            var res = servces.GetLeaveByID(id);
            if(res == null)
            {

                return NotFound();
            }
            return Ok(servces.GetLeaveByID(id));
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateLeave(int id, T_ONLEAVE_FORM leave)
        {
            
            try
            {
                servces.UpdateLeave(id, leave);
                return NoContent();
            }
            catch
            {
                return NotFound();
            }
        }

        //[HttpDelete]
        //[Route("{id}")]
        //public IActionResult DeleteLeave(int id)
        //{
        //    var getRes = leaveList.FirstOrDefault(p => p.id == id);
        //    if (getRes == null)
        //    {
        //        return NotFound();

        //    }
        //    leaveList.Remove(getRes);
        //    return NoContent();
        //}
        //[HttpPost]
        //public IActionResult InserLeave(LeaveDetails leave)
        //{
        //    leaveList.Add(leave);

        //    return NoContent();
        //}


    }
}
