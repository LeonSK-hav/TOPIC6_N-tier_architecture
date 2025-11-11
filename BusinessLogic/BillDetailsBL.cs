using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BillDetailsBL
    {
        BillDetailsDA detailsDA = new BillDetailsDA();

        public List<BillDetails> GetAll()
        {
            return detailsDA.GetAll();
        }

        public int Insert(BillDetails detail)
        {
            return detailsDA.Insert_Update_Delete(detail, 0);
        }

        public int Update(BillDetails detail)
        {
            return detailsDA.Insert_Update_Delete(detail, 1);
        }

        public int Delete(BillDetails detail)
        {
            return detailsDA.Insert_Update_Delete(detail, 2);
        }
    }
}
