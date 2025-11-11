using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class BillDetailsDA
    {
        public List<BillDetails> GetAll()
        {
            List<BillDetails> list = new List<BillDetails>();

            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();

                SqlCommand command = sqlConn.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = Ultilities.BillDetails_GetAll;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BillDetails detail = new BillDetails
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        InvoiceID = Convert.ToInt32(reader["InvoiceID"]),
                        FoodID = Convert.ToInt32(reader["FoodID"]),
                        Quantity = Convert.ToInt32(reader["Quantity"])
                    };
                    list.Add(detail);
                }
            }

            return list;
        }

        public int Insert_Update_Delete(BillDetails detail, int action)
        {
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();

                SqlCommand command = sqlConn.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = Ultilities.BillDetails_InsertUpdateDelete;

                SqlParameter IDPara = new SqlParameter("@ID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = detail.ID
                };
                command.Parameters.Add(IDPara);

                command.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = detail.InvoiceID;
                command.Parameters.Add("@FoodID", SqlDbType.Int).Value = detail.FoodID;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = detail.Quantity;
                command.Parameters.Add("@Action", SqlDbType.Int).Value = action;

                command.ExecuteNonQuery();
                return (int)command.Parameters["@ID"].Value;
            }
        }

        // ---- ADD ITEM via SP Bill_AddItem (returns BillDetails.ID) ----
        public int AddItemToBill(int invoiceID, int foodID, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(Ultilities.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Ultilities.Bill_AddItem;

                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);
                cmd.Parameters.AddWithValue("@FoodID", foodID);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                SqlParameter outParam = new SqlParameter("@OutID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                cmd.ExecuteNonQuery();

                int outId = 0;
                int.TryParse(outParam.Value.ToString(), out outId);
                return outId;
            }
        }

        // ---- Get details by InvoiceID ----
        public List<BillDetails> GetByInvoiceID(int invoiceID)
        {
            List<BillDetails> list = new List<BillDetails>();
            using (SqlConnection conn = new SqlConnection(Ultilities.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT ID, InvoiceID, FoodID, Quantity FROM BillDetails WHERE InvoiceID = @InvoiceID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    BillDetails d = new BillDetails
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        InvoiceID = Convert.ToInt32(reader["InvoiceID"]),
                        FoodID = Convert.ToInt32(reader["FoodID"]),
                        Quantity = Convert.ToInt32(reader["Quantity"])
                    };
                    list.Add(d);
                }
            }
            return list;
        }

        // ---- Delete detail by ID ----
        public int DeleteByID(int id)
        {
            BillDetails d = new BillDetails { ID = id };
            return Insert_Update_Delete(d, 2); // action 2 = delete per pattern
        }
    }
}
