using Task_Board_Api.Models.Task;

namespace Task_Board_Api.Repository
{
    
    public interface ITaskRpository
    {

        //Get all task
        Task<IEnumerable<TaskItem>> FetchAllTask(int userId);

        //Get a single task by its id
        Task<TaskItem?>GetTaskById(int id,int userId);

        //Create a new Task
        Task CreateTask(TaskItem taskItem);

        //Update an existing task
        Task UpdateTask(TaskItem taskItem);

        //Delete an existing task
        Task DeleteTask(int id,int userId);

       





    }
}