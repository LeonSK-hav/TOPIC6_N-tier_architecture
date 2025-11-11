using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BillsBL
    {
        BillsDA billDA = new BillsDA();

        public List<Bills> GetAll()
        {
            return billDA.GetAll();
        }

        public int Insert(Bills bill)
        {
            return billDA.Insert_Update_Delete(bill, 0);
        }

        public int Update(Bills bill)
        {
            return billDA.Insert_Update_Delete(bill, 1);
        }

        public int Delete(Bills bill)
        {
            return billDA.Insert_Update_Delete(bill, 2);
        }
    }
}
