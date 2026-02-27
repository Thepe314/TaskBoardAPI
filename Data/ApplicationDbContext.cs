using Microsoft.EntityFrameworkCore;
using Task_Board_Api.Models.Task;
using Task_Board_Api.Models.TaskBoardUser;

namespace Task_Board_Api.Data
{

    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ) : base(options)
        {

        }

        //Tables Associated with the projects

        public DbSet<TaskItem> TaskItems {get;set;}

        public DbSet<User> Users {get;set;}
    }

}
