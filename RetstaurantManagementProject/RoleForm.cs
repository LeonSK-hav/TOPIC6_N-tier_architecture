using BusinessLogic;
using DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetstaurantManagementProject
{
    public partial class RoleForm : Form
    {
        List<Role> listRole = new List<Role>();
        Role roleCurrent = new Role();

        public RoleForm()
        {
            InitializeComponent();
            LoadRoleData();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtRoleName.Text = "";
            txtPath.Text = "";
            txtNotes.Text = "";
            roleCurrent = new Role();
        }
        private void LoadRoleData()
        {
            RoleBL roleBL = new RoleBL();
            listRole = roleBL.GetAll();
            lsvRoles.Items.Clear();
            int count = 1;
            foreach (Role r in listRole)
            {
                ListViewItem item = lsvRoles.Items.Add(count.ToString());
                item.SubItems.Add(r.ID.ToString());
                item.SubItems.Add(r.RoleName);
                item.SubItems.Add(r.Path);
                item.SubItems.Add(r.Notes);
                count++;
            }
        }

        private void lsvRoles_Click(object sender, EventArgs e)
        {
            if (lsvRoles.SelectedItems.Count == 0) return;

            string idStr = lsvRoles.SelectedItems[0].SubItems[1].Text;
            roleCurrent = listRole.Find(r => r.ID.ToString() == idStr);

            txtRoleName.Text = roleCurrent.RoleName;
            txtPath.Text = roleCurrent.Path;
            txtNotes.Text = roleCurrent.Notes;
        }

        private int InsertRole()
        {
            Role r = new Role
            {
                RoleName = txtRoleName.Text.Trim(),
                Path = txtPath.Text.Trim(),
                Notes = txtNotes.Text.Trim()
            };
            RoleBL roleBL = new RoleBL();
            return roleBL.Insert(r);
        }

        private int UpdateRole()
        {
            roleCurrent.RoleName = txtRoleName.Text.Trim();
            roleCurrent.Path = txtPath.Text.Trim();
            roleCurrent.Notes = txtNotes.Text.Trim();
            RoleBL roleBL = new RoleBL();
            return roleBL.Update(roleCurrent);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (InsertRole() > 0)
            {
                LoadRoleData();
                ClearFields();
                MessageBox.Show("Thêm role thành công!");
            }
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateRole() > 0)
            {
                LoadRoleData();
                ClearFields();
                MessageBox.Show("Cập nhật role thành công!");
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa role này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                RoleBL roleBL = new RoleBL();
                if (roleBL.Delete(roleCurrent) > 0)
                {
                    LoadRoleData();
                    ClearFields();
                    MessageBox.Show("Xóa role thành công!");
                }
                else
                    MessageBox.Show("Xóa thất bại!");
            }
        }
    }
}
