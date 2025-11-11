using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class RoleDA
    {
        public List<Role> GetAll()
        {
            List<Role> list = new List<Role>();
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.Role_GetAll;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Role role = new Role
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        RoleName = reader["RoleName"].ToString(),
                        Path = reader["Path"] == DBNull.Value ? "" : reader["Path"].ToString(),
                        Notes = reader["Notes"] == DBNull.Value ? "" : reader["Notes"].ToString()
                    };
                    list.Add(role);
                }
            }
            return list;
        }

        public int Insert_Update_Delete(Role role, int action)
        {
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                SqlCommand cmd = sqlConn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.Role_InsertUpdateDelete;

                cmd.Parameters.AddWithValue("@ID", role.ID);
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                cmd.Parameters.AddWithValue("@Path", role.Path);
                cmd.Parameters.AddWithValue("@Notes", role.Notes);
                cmd.Parameters.AddWithValue("@Action", action);

                // ✅ Thêm tham số nhận RETURN VALUE
                SqlParameter returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int);
                returnParam.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnParam);

                cmd.ExecuteNonQuery();

                return Convert.ToInt32(returnParam.Value);
            }
        }
    }
}
