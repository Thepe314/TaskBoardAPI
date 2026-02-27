using System.ComponentModel.DataAnnotations;
using Task_Board_Api.Models;
using Task_Board_Api.Models.TaskBoardUser;


namespace Task_Board_Api.Models.Task
{
    
    public class TaskItem
    {
        //Attributes of TaskItems

        public int Id{get;set;}

        [Required]
        public required string Title{get;set;}

        [MaxLength(500)]
        public string? Content{get;set;}
        
        [Required]
        public required string Category{get;set;}

        //Using string for simplicity
        //can refactor to an enum to safely handle multiple status values
        public string Status{get;set;} = "To-do";

        //Relationship : many task to one user
        public User? User {get;set;} 

        public int UserId{get;set;}

    }
}