using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class RoleBL
    {
        RoleDA roleDA = new RoleDA();

        public List<Role> GetAll()
        {
            return roleDA.GetAll();
        }

        public int Insert(Role role)
        {
            return roleDA.Insert_Update_Delete(role, 0);
        }

        public int Update(Role role)
        {
            return roleDA.Insert_Update_Delete(role, 1);
        }

        public int Delete(Role role)
        {
            return roleDA.Insert_Update_Delete(role, 2);
        }
    }
}
