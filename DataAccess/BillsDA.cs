using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class BillsDA
    {
        public List<Bills> GetAll()
        {
            List<Bills> list = new List<Bills>();

            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();

                SqlCommand command = sqlConn.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = Ultilities.Bills_GetAll;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Bills bill = new Bills
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Name = reader["Name"].ToString(),
                        TableID = Convert.ToInt32(reader["TableID"]),
                        Amount = Convert.ToInt32(reader["Amount"]),
                        Discount = Convert.ToSingle(reader["Discount"]),
                        Tax = Convert.ToSingle(reader["Tax"]),
                        Status = Convert.ToBoolean(reader["Status"]),
                        CheckoutDate = reader["CheckoutDate"] == DBNull.Value
                            ? null
                            : (DateTime?)reader["CheckoutDate"],
                        Account = reader["Account"].ToString()
                    };

                    list.Add(bill);
                }
            }

            return list;
        }

        public int Insert_Update_Delete(Bills bill, int action)
        {
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();

                SqlCommand command = sqlConn.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = Ultilities.Bills_InsertUpdateDelete;

                SqlParameter IDPara = new SqlParameter("@ID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = bill.ID
                };
                command.Parameters.Add(IDPara);

                command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = bill.Name;
                command.Parameters.Add("@TableID", SqlDbType.Int).Value = bill.TableID;
                command.Parameters.Add("@Amount", SqlDbType.Int).Value = bill.Amount;
                command.Parameters.Add("@Discount", SqlDbType.Float).Value = bill.Discount;
                command.Parameters.Add("@Tax", SqlDbType.Float).Value = bill.Tax;
                command.Parameters.Add("@Status", SqlDbType.Bit).Value = bill.Status;
                command.Parameters.Add("@CheckoutDate", SqlDbType.DateTime).Value =
                    (object)bill.CheckoutDate ?? DBNull.Value;
                command.Parameters.Add("@Account", SqlDbType.NVarChar, 200).Value = bill.Account;
                command.Parameters.Add("@Action", SqlDbType.Int).Value = action;

                // Thực thi
                command.ExecuteNonQuery();

                // Luôn trả về ID mới (Insert) hoặc ID hiện tại (Update/Delete)
                return (int)command.Parameters["@ID"].Value;
            }
        }
    }
}
