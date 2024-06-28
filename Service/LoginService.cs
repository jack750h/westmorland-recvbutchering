using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LoginService
    {
        private readonly LoginRepo repo;

        public LoginService()
        {
            repo = new LoginRepo();
        }

        public Login ValidateUser(string username, string password)
        {
            return repo.ValidateUser(username, password);
        }

        public bool UpdateLoginTime(int userID)
        {
            return repo.UpdateLoginTime(userID);
        }

        public List<Login> GetAccounts()
        {
            return repo.GetAccounts();
        }

        public Login GetAccount(int userID)
        {
            return repo.GetAccount(userID);
        }

        public List<AccessLevel> GetAccessLevels()
        {
            return repo.GetAccessLevels();
        }

        public bool DoesUsernameExist(string username)
        {
            return repo.DoesUsernameExist(username);
        }

        public bool CreateAccount(Login info)
        {
            return repo.CreateAccount(info);
        }

        public bool EditAccount(Login info)
        {
            return repo.EditAccount(info);
        }
    }
}
