using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.BDO.Models;

namespace UI.DAL.Interface
{
    public interface IUserRepository
    {
        (bool Success, string Message) Login(string email, string password );

        List<UserCreate> GetUsers();
        bool CreateUser(UserCreate userCreate);
        bool IsertUser(UserCreate userCreate);
        bool UpdateUser(UserCreate userCreate);
        bool DeleteUser(int Userid);
        bool IsEmailExists(string email);
        bool IsUserExists(int Userid);
    }
}
