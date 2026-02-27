using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task_Board_Api.Models;
using Task_Board_Api.Models.Task;
using Task_Board_Api.Repository;
using TASKBOARD.Models;


namespace Task_Board_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        //Read only only this class can access it
        private readonly ITaskRpository _taskRepo;

       private readonly IUserRepository _uRepo;

        public TaskController(ITaskRpository taskrepo, IUserRepository uRepo)
        {
            _taskRepo = taskrepo;
            _uRepo = uRepo;
        }

        //ENDPOINTS 

        //Get all Tasks related to associated to a user id
        [HttpGet]
        public async Task<IActionResult> GetAllTask(int userId)
        {
            var task = await _taskRepo.FetchAllTask(userId);
            if(task == null)
            {
                return NotFound(new{Message ="Tasks dont not exist"});
            }

            return Ok(new{Message = "All task related to user gotten",task});
        }

         //Get all Tasks related or associated to a user id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskById(int id, int userId)
        {
            
            var task = await _taskRepo.GetTaskById(id,userId);
            if(task == null)
            {
                return NotFound(new{Message ="Task dont not exist"});
            }

            return Ok(new{Message = "A task related to user",task});
        }

         //User post a new task
        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskCreateDTO taskCreateDTO,int userId)
        {
            //1. fetch user id first
            var user = await _uRepo.GetByUserId(userId);
            if(user == null)
            {
                return BadRequest("userId not found");
            }

            var taskItem = new TaskItem
            {
                Title = taskCreateDTO.Title,
                Status = taskCreateDTO.Status,
                Content = taskCreateDTO.Content,
                Category = taskCreateDTO.Category,
                UserId = userId,
           
            };
            
            await _taskRepo.CreateTask(taskItem);

            var response = new
            {
                taskItem.Id,
                taskItem.Category,
                taskItem.Content,
                taskItem.Status,
                taskItem.Title,
            };
            

            return Ok(new{Message = "New task created",response});
        }

         [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTask(TaskUpdateDTO dto, int id,int userId)
        {

            var existing = await _uRepo.GetByUserId(userId);
            if(existing == null )
            {
                return BadRequest("User does not exist");
            }
            
            var task = await _taskRepo.GetTaskById(userId,id);
            
           if(task == null )
            {
                return BadRequest("Task does not exist");
            }


            task.Title = dto.Title;
            task.Category = dto.Category;
            task.Content = dto.Content;
            task.Status = dto.Status;

            await _taskRepo.UpdateTask(task);

            var response = new
            {
               task.Category,
               task.Content,
               task.Status,
               task.Title,
            };


            return Ok(new{Message = "Task has been updated",response});
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id, int userId)
        {
            //check if user exist
            var user = await _uRepo.GetByUserId(userId);
            if(user == null )
            {
                return BadRequest("User does not exist");
            }
            //check if task exist
            var task = await _taskRepo.GetTaskById(id,userId);
            if(task == null )
            {
                return BadRequest("Task does not exist");
            }
            
            
            await _taskRepo.DeleteTask(id,userId);
            


            return Ok(new{Message = "Task has been deleted",task});
        }
    }
}
