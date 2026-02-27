using Microsoft.EntityFrameworkCore;
using Task_Board_Api.Data;
using Task_Board_Api.Models.Task;

namespace Task_Board_Api.Repository
{
    
    public class TaskRepository :ITaskRpository
    {
        //Readonly only this class can access it
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //This is CRUD.
        //Get all task
        public async Task<IEnumerable<TaskItem>> FetchAllTask(int userId)
        {
            return await _context.TaskItems
            .Where(t=> t.UserId ==userId)
            .ToListAsync();
        }

        //Get a single task by its id
        public async Task<TaskItem?>GetTaskById(int id,int userId)
        {
            return await _context.TaskItems
            .FirstOrDefaultAsync(t => t.UserId == userId && t.Id == id);
        }

        //Create a new Task
        public async Task CreateTask(TaskItem taskItem)
        {
            await _context.TaskItems.AddAsync(taskItem);
            await _context.SaveChangesAsync();

        }

        //Update an existing task
        public async Task UpdateTask(TaskItem taskItem)
        {
           var existing = await _context.TaskItems
           .FirstOrDefaultAsync(t=> t.Id == taskItem.Id && t.UserId == taskItem.UserId);

           if(existing == null)
            {
                return;
            }
            
            existing.Title = taskItem.Title;
            existing.Content = taskItem.Content;
            existing.Category = taskItem.Category;
            existing.Status = taskItem.Status;
        
           await _context.SaveChangesAsync();


        }

        //Delete an existing task
        public async Task DeleteTask(int id,int userId)
        {
            var existing = await _context.TaskItems
            .FirstOrDefaultAsync(t=> t.Id == id && t.UserId == userId);
            
            if(existing == null)
            {
                
                return;
            }
        
            _context.TaskItems.Remove(existing);
            await _context.SaveChangesAsync();
            
        }
    }
}