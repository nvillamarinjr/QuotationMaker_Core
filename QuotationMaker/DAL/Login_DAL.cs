using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace QuotationMaker.DAL
{
    public class Login_DAL
    {
        private readonly string _connectionString;

        public Login_DAL(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("QuotationMaker");
        }

        public bool ValidateUser(string username, string password)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("spr_ValidateUser", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            con.Open();
            var result = (int)cmd.ExecuteScalar();

            return result == 1;
        }

        public bool GetUserName(string username, out string fullName)
        {

            fullName = string.Empty;

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("spr_UsersName", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);


            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                fullName = reader["Name"].ToString();
                return Convert.ToInt32(reader["IsAdmin"]) == 1;
            }

            return false;
        }
    }
}
