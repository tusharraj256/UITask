using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.BDO.Models;
using UI.DAL.Interface;


namespace UI.DAL.Repository
{
    public class UserRepositry : IUserRepository
    {

        private readonly string connectionString = "Server=DESKTOP-RFA087M;Database=UITask;Trusted_Connection=True;TrustServerCertificate=True;";

        public (bool Success, string Message) Login(string email, string password)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("Sp_LoginUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string message = reader["Message"].ToString();
                    bool success = Convert.ToInt32(reader["Status"]) == 1;
                    return (success, message);
                }
            }

            return (false, "Unknown error");
        }


        public List<UserCreate> GetUsers()
        {
            List<UserCreate> users = new();
            using (SqlConnection con = new(connectionString))
            {
                SqlCommand cmd = new("sp_GetUsers", con) { CommandType = CommandType.StoredProcedure };
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new UserCreate
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        MobileNumber = reader["Mobile"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Address = reader["Address"].ToString(),
                        FileUpload = reader["ImagePath"].ToString(),
                         Password= reader["password"].ToString()
                    });
                }
            }
            return users;
        }

        public bool DeleteUser(int userId)
        {
            using SqlConnection con = new(connectionString);
            SqlCommand cmd = new("sp_DeleteUser", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@UserId", userId);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool IsEmailExists(string email)
        {
            return GetUsers().Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsMobileExists(string mobile)
        {
            return GetUsers().Any(u => u.MobileNumber == mobile);
        }

        public bool login(string email, string password, out UserCreate model)
        {
            throw new NotImplementedException();
        }

        public bool CreateUser(UserCreate user)
        {
            using SqlConnection con = new(connectionString);
            SqlCommand cmd = new("sp_InsertUser", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Mobile", user.MobileNumber);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@Address", user.Address);
            cmd.Parameters.AddWithValue("@ImagePath", user.FileUpload ?? "");
            cmd.Parameters.AddWithValue("@Password", user.Password);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool IsertUser(UserCreate userCreate)
        {
            throw new NotImplementedException();
        }

        public bool UpdateUser(UserCreate user)
        {
            using SqlConnection con = new(connectionString);
            SqlCommand cmd = new("sp_UpdateUser", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@UserId", user.UserId);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Mobile", user.MobileNumber);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@Address", user.Address);
            cmd.Parameters.AddWithValue("@ImagePath", user.FileUpload ?? "");
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool IsUserExists(string email)
        {
            throw new NotImplementedException();
        }

        public bool IsUserExists(int Userid)
        {
            throw new NotImplementedException();
        }

        
    }

}
