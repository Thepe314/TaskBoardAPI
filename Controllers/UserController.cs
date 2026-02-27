using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using Task_Board_Api.Repository;


namespace TaskBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        //Read only only this class can access in

       private readonly IUserRepository _uRepo;

        public UserController(IUserRepository uRepo)
        {
            _uRepo = uRepo;
        }

        //ENDPOINTS 

        //Get all users

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var existing = await _uRepo.GetAllUsers();
            if(existing == null)
            {
                return NotFound(new {Message = "Users not found"});
            }

             return Ok(new{Message = "All task related to user gotten",existing});
        }

    }
}
