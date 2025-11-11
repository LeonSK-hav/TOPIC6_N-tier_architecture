using BusinessLogic;
using DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetstaurantManagementProject
{
    public partial class RoleAccountForm : Form
    {
        List<RoleAccount> listRA = new List<RoleAccount>();
        RoleAccount raCurrent = new RoleAccount();
        public RoleAccountForm()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadRoleAccountData();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void LoadComboBoxes()
        {
            // Load Accounts
            AccountBL accBL = new AccountBL();
            cbbAccount.DataSource = accBL.GetAll();
            cbbAccount.DisplayMember = "AccountName";
            cbbAccount.ValueMember = "AccountName";

            // Load Roles
            RoleBL roleBL = new RoleBL();
            cbbRole.DataSource = roleBL.GetAll();
            cbbRole.DisplayMember = "RoleName";
            cbbRole.ValueMember = "ID";
        }

        private void LoadRoleAccountData()
        {
            RoleAccountBL raBL = new RoleAccountBL();
            listRA = raBL.GetAll();
            lsvRoleAccounts.Items.Clear();
            int count = 1;

            foreach (RoleAccount ra in listRA)
            {
                ListViewItem item = lsvRoleAccounts.Items.Add(count.ToString());
                item.SubItems.Add(ra.RoleName);
                item.SubItems.Add(ra.AccountName);
                item.SubItems.Add(ra.Actived ? "Yes" : "No");
                item.SubItems.Add(ra.Notes);
                count++;
            }
        }
        private void lsvRoleAccounts_Click(object sender, EventArgs e)
        {
            if (lsvRoleAccounts.SelectedItems.Count == 0) return;

            string roleName = lsvRoleAccounts.SelectedItems[0].SubItems[1].Text;
            string accountName = lsvRoleAccounts.SelectedItems[0].SubItems[2].Text;

            raCurrent = listRA.Find(r => r.RoleName == roleName && r.AccountName == accountName);

            cbbRole.SelectedValue = raCurrent.RoleID;
            cbbAccount.SelectedValue = raCurrent.AccountName;
            chkActived.Checked = raCurrent.Actived;
            txtNotes.Text = raCurrent.Notes;
        }

        private void ClearFields()
        {
            cbbRole.SelectedIndex = 0;
            cbbAccount.SelectedIndex = 0;
            chkActived.Checked = false;
            txtNotes.Text = "";
            raCurrent = new RoleAccount();
        }

        private int InsertRA()
        {
            RoleAccount ra = new RoleAccount
            {
                RoleID = (int)cbbRole.SelectedValue,
                AccountName = cbbAccount.SelectedValue.ToString(),
                Actived = chkActived.Checked,
                Notes = txtNotes.Text.Trim()
            };
            RoleAccountBL raBL = new RoleAccountBL();
            return raBL.Insert(ra);
        }

        private int UpdateRA()
        {
            raCurrent.RoleID = (int)cbbRole.SelectedValue;
            raCurrent.AccountName = cbbAccount.SelectedValue.ToString();
            raCurrent.Actived = chkActived.Checked;
            raCurrent.Notes = txtNotes.Text.Trim();

            RoleAccountBL raBL = new RoleAccountBL();
            return raBL.Update(raCurrent);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (InsertRA() > 0)
            {
                LoadRoleAccountData();
                ClearFields();
                MessageBox.Show("Thêm RoleAccount thành công!");
            }
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateRA() > 0)
            {
                LoadRoleAccountData();
                ClearFields();
                MessageBox.Show("Cập nhật RoleAccount thành công!");
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa RoleAccount này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                RoleAccountBL raBL = new RoleAccountBL();
                if (raBL.Delete(raCurrent) > 0)
                {
                    LoadRoleAccountData();
                    ClearFields();
                    MessageBox.Show("Xóa RoleAccount thành công!");
                }
                else
                    MessageBox.Show("Xóa thất bại!");
            }
        }
    }
}
