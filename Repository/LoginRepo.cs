using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class LoginRepo
    {
        private readonly DataAccess db;
        private readonly KSDataAccess ksDB;

        public LoginRepo()
        {
            db = new DataAccess();
        }

        public Login ValidateUser(string userName, string password)
        {
            Login user = null;

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, userName, ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 65535, HashPassword(password), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spValidateUser", parms);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                user = PopulateLogin(row);
            }

            return user;
        }

        public bool UpdateLoginTime(int userID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@UserID", SqlDbType.Int, 0, userID, ParameterDirection.Input)
            };

            return db.SendData("spUpdateLoginTime", parms) > 0;
        }

        public List<Login> GetAccounts()
        {
            List<Login> info = new List<Login>();

            DataTable dt = db.GetData("spGetAccounts");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateLogin(row));
            }

            return info;
        }

        public Login GetAccount(int userID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@UserID", SqlDbType.Int, 0, userID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetAccount", parms);

            return PopulateLogin(dt.Rows[0]);
        }

        public List<AccessLevel> GetAccessLevels()
        {
            List<AccessLevel> info = new List<AccessLevel>();

            DataTable dt = db.GetData("spGetAccessLevels");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateAccessLevel(row));
            }

            return info;
        }

        public bool DoesUsernameExist(string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input)
            };

            return (int)db.GetValue("spDoesUsernameExist", parms) > 0;
        }

        public bool CreateAccount(Login info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, info.Username, ParameterDirection.Input),
                new ParmStruct("@FirstName", SqlDbType.VarChar, 100, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 100, info.LastName, ParameterDirection.Input),
                new ParmStruct("@Email", SqlDbType.VarChar, 65535, info.EmailAddress, ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 65535, HashPassword(info.Password), ParameterDirection.Input),
                new ParmStruct("@AccessID", SqlDbType.Int, 0, info.AccessID, ParameterDirection.Input)
            };

            return db.SendData("spCreateAccount", parms) > 0;
        }

        public bool EditAccount(Login info)
        {
            if (string.IsNullOrEmpty(info.Password) || string.IsNullOrWhiteSpace(info.Password))
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@UserID", SqlDbType.Int, 0, info.UserID, ParameterDirection.Input),
                    new ParmStruct("@FirstName", SqlDbType.VarChar, 100, info.FirstName, ParameterDirection.Input),
                    new ParmStruct("@LastName", SqlDbType.VarChar, 100, info.LastName, ParameterDirection.Input),
                    new ParmStruct("@Email", SqlDbType.VarChar, 65535, info.EmailAddress, ParameterDirection.Input),
                    new ParmStruct("@AccessID", SqlDbType.Int, 0, info.AccessID, ParameterDirection.Input)
                };

                return db.SendData("spEditAccountNoPassword", parms) > 0;
            }
            else
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@UserID", SqlDbType.Int, 0, info.UserID, ParameterDirection.Input),
                    new ParmStruct("@FirstName", SqlDbType.VarChar, 100, info.FirstName, ParameterDirection.Input),
                    new ParmStruct("@LastName", SqlDbType.VarChar, 100, info.LastName, ParameterDirection.Input),
                    new ParmStruct("@Email", SqlDbType.VarChar, 65535, info.EmailAddress, ParameterDirection.Input),
                    new ParmStruct("@Password", SqlDbType.VarChar, 65535, HashPassword(info.Password), ParameterDirection.Input),
                    new ParmStruct("@AccessID", SqlDbType.Int, 0, info.AccessID, ParameterDirection.Input)
                };

                return db.SendData("spEditAccountAndPassword", parms) > 0;
            }
        }

        #region Private Methods
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static Login PopulateLogin(DataRow row)
        {
            Login info = new Login()
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                FirstName = row["FirstName"].ToString(),
                LastName = row["LastName"].ToString(),
                FullName = row["FullName"].ToString(),
                EmailAddress = row["EmailAddress"].ToString(),
                AccessID = Convert.ToInt32(row["AccessID"]),
                AccessName = row["AccessName"].ToString()
            };

            if (row.IsNull("LastLoggedIn"))
                info.LastLoggedIn = null;
            else
                info.LastLoggedIn = Convert.ToDateTime(row["LastLoggedIn"]);

            return info;
        }

        private static AccessLevel PopulateAccessLevel(DataRow row)
        {
            return new AccessLevel
            {
                AccessID = Convert.ToInt32(row["AccessID"]),
                AccessName = row["AccessName"].ToString()
            };
        }
        #endregion
    }
}
