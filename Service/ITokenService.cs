

using Task_Board_Api.Models.TaskBoardUser;

namespace Task_Board_Api.Service
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}