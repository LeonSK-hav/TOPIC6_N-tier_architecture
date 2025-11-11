using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class RoleAccountDA
    {
        public List<RoleAccount> GetAll()
        {
            List<RoleAccount> list = new List<RoleAccount>();
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.RoleAccount_GetAll;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    RoleAccount ra = new RoleAccount
                    {
                        RoleID = Convert.ToInt32(reader["RoleID"]),
                        RoleName = reader["RoleName"].ToString(),
                        AccountName = reader["AccountName"].ToString(),
                        Actived = Convert.ToBoolean(reader["Actived"]),
                        Notes = reader["Notes"] == DBNull.Value ? "" : reader["Notes"].ToString()
                    };
                    list.Add(ra);
                }
            }
            return list;
        }

        public int Insert_Update_Delete(RoleAccount ra, int action)
        {
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.RoleAccount_InsertUpdateDelete;

                cmd.Parameters.AddWithValue("@RoleID", ra.RoleID);
                cmd.Parameters.AddWithValue("@AccountName", ra.AccountName);
                cmd.Parameters.AddWithValue("@Actived", ra.Actived);
                cmd.Parameters.AddWithValue("@Notes", ra.Notes);
                cmd.Parameters.AddWithValue("@Action", action);

                // Thêm ReturnValue để lấy kết quả từ SP
                SqlParameter returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int);
                returnParam.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnParam);

                cmd.ExecuteNonQuery();

                return Convert.ToInt32(returnParam.Value);
            }
        }
    }
}
