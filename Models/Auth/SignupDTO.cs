using System.ComponentModel.DataAnnotations;

namespace TASKBOARD.Models.Auth
{
    public class SignupDto
    {

        [Required]
        [EmailAddress]
        public required string Email {get;set;} 

        [Required]
        public required string Username{get;set;}

        [Required]
        [MinLength(6)]
        public required string Password{get;set;}

        
    }
}