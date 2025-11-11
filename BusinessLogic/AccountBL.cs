using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class AccountBL
    {
        AccountDA accountDA = new AccountDA();

        public List<Account> GetAll()
        {
            return accountDA.GetAll();
        }

        public int Insert(Account acc)
        {
            return accountDA.Insert_Update_Delete(acc, 0);
        }

        public int Update(Account acc)
        {
            return accountDA.Insert_Update_Delete(acc, 1);
        }

        public int Delete(Account acc)
        {
            return accountDA.Insert_Update_Delete(acc, 2);
        }
    }
}
