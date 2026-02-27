using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Task_Board_Api.Models.TaskBoardUser;



namespace Task_Board_Api.Repository
{
    
    public interface IUserRepository
    {

        //Signup

        Task CreateUser(User user);


        //login so gotta check by either email or id

        Task<User?> GetByUserEmail(string email);

        Task<User?> GetByUserId(int id);
        

        //Get all users
       Task<IEnumerable<User>> GetAllUsers();

        



    }
}