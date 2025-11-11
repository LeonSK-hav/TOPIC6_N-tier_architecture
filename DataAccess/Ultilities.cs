using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DataAccess
{
    internal class Ultilities
    {
        private static string StrName = "KetNoiDB";
        public static string ConnectionString = ConfigurationManager.ConnectionStrings[StrName].ConnectionString;
        public static string Food_GetAll = "Food_GetAll";
        public static string Food_InsertUpdateDelete = "Food_InsertUpdateDelete";
        public static string Category_GetAll = "Category_GetAll";
        public static string Category_InsertUpdateDelete = "Category_InsertUpdateDelete";
        public static string Table_GetAll = "Table_GetAll";
        public static string Table_InsertUpdateDelete = "Table_InsertUpdateDelete";
        public static string Bills_GetAll = "Bills_GetAll";
        public static string Bills_InsertUpdateDelete = "Bills_InsertUpdateDelete";
        public static string BillDetails_GetAll = "BillDetails_GetAll";
        public static string BillDetails_InsertUpdateDelete = "BillDetails_InsertUpdateDelete";
        public static string Account_GetAll = "Account_GetAll";
        public static string Account_InsertUpdateDelete = "Account_InsertUpdateDelete";
        public static string Role_GetAll = "Role_GetAll";
        public static string Role_InsertUpdateDelete = "Role_InsertUpdateDelete";
        public static string RoleAccount_GetAll = "RoleAccount_GetAll";
        public static string RoleAccount_InsertUpdateDelete = "RoleAccount_InsertUpdateDelete";
        public static string Bill_AddItem = "Bill_AddItem";
        public static string Bills_GetOpenByTable = "Bills_GetOpenByTable";
        public static string Bill_Checkout = "Bill_Checkout";

    }

}
