    using System.ComponentModel.DataAnnotations;

namespace TASKBOARD.Models
{
    
    public class TaskUpdateDTO
    {
        //Attributes of TaskItems

        [Required]
        public required string Title{get;set;}

        [MaxLength(500)]
        public string? Content{get;set;}
        
        [Required]
        public required string Category{get;set;}

        //Using string for simplicity
        //can refactor to an enum to safely handle multiple status values
        public string Status{get;set;} = "To-do";


    }
}