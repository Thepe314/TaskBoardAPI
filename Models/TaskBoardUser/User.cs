using System.ComponentModel.DataAnnotations;
using Task_Board_Api.Models.Task;

namespace Task_Board_Api.Models.TaskBoardUser
{
    public class User
    {
        public int Id{get;set;}

        [Required]
        [EmailAddress]
        public required string Email {get;set;}
        
        [Required]
        public required string Password{get;set;}

        [Required]
        public required string username{get;set;}

        //Relationship of one users can have many task
        public List<TaskItem>? taskItems {get;set;}
        
        }
    }
