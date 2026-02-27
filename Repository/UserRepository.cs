using Microsoft.EntityFrameworkCore;
using Task_Board_Api.Data;
using Task_Board_Api.Models.TaskBoardUser;


namespace Task_Board_Api.Repository
{

    public class UserRepository : IUserRepository
    {
        //readonly private
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //For Auth

        //Signup

        public async Task CreateUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

        }


        //login so gotta check by either email or id

       public async Task<User?> GetByUserEmail(string email)
        {
            return await _context.Users
            .FirstOrDefaultAsync(u=> u.Email == email);
        }

       public async Task<User?> GetByUserId(int id)
        {
            return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);
        }
        

        //For CRUD IN user 
          
        //Get all Existing user
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }


    }

}