using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class AccountDA
    {
        public List<Account> GetAll()
        {
            List<Account> list = new List<Account>();
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.Account_GetAll;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Account acc = new Account
                    {
                        AccountName = reader["AccountName"].ToString(),
                        Password = reader["Password"] == DBNull.Value ? "" : reader["Password"].ToString(),
                        FullName = reader["FullName"] == DBNull.Value ? "" : reader["FullName"].ToString(),
                        Email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString(),
                        Tell = reader["Tell"] == DBNull.Value ? "" : reader["Tell"].ToString(),
                        DateCreated = reader["DateCreated"] == DBNull.Value
                    ? DateTime.Now
                    : Convert.ToDateTime(reader["DateCreated"])
                    };

                    list.Add(acc);
                }
            }
            return list;
        }

        public int Insert_Update_Delete(Account acc, int action)
        {
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.Account_InsertUpdateDelete;

                cmd.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = acc.AccountName;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = acc.Password;
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 200).Value = acc.FullName;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 200).Value = acc.Email;
                cmd.Parameters.Add("@Tell", SqlDbType.NVarChar, 50).Value = acc.Tell;
                cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = acc.DateCreated;
                cmd.Parameters.Add("@Action", SqlDbType.Int).Value = action;

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
