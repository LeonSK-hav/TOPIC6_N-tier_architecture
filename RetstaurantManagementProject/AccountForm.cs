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
    public partial class AccountForm : Form
    {
        List<Account> listAccount = new List<Account>();
        Account accCurrent = new Account();
        public AccountForm()
        {
            InitializeComponent();
            LoadAccountData();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            txtAccountName.Text = "";
            txtPassword.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtTell.Text = "";
            dtpDateCreated.Value = DateTime.Now;
        }

        private void LoadAccountData()
        {
            AccountBL accBL = new AccountBL();
            listAccount = accBL.GetAll();
            lsvAccounts.Items.Clear();
            int count = 1;

            foreach (Account acc in listAccount)
            {
                ListViewItem item = lsvAccounts.Items.Add(count.ToString());
                item.SubItems.Add(acc.AccountName);
                item.SubItems.Add(acc.FullName);
                item.SubItems.Add(acc.Email);
                item.SubItems.Add(acc.Tell);
                item.SubItems.Add(acc.DateCreated.ToString("dd/MM/yyyy"));
                count++;
            }
        }

        private void lsvAccounts_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvAccounts.Items.Count; i++)
            {
                if (lsvAccounts.Items[i].Selected)
                {
                    accCurrent = listAccount[i];
                    txtAccountName.Text = accCurrent.AccountName;
                    txtPassword.Text = accCurrent.Password;
                    txtFullName.Text = accCurrent.FullName;
                    txtEmail.Text = accCurrent.Email;
                    txtTell.Text = accCurrent.Tell;
                    dtpDateCreated.Value = accCurrent.DateCreated;
                }
            }
        }

        private int InsertAccount()
        {
            Account acc = new Account
            {
                AccountName = txtAccountName.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Tell = txtTell.Text.Trim(),
                DateCreated = dtpDateCreated.Value
            };

            AccountBL accBL = new AccountBL();
            return accBL.Insert(acc);
        }

        private int UpdateAccount()
        {
            Account acc = accCurrent;
            acc.Password = txtPassword.Text.Trim();
            acc.FullName = txtFullName.Text.Trim();
            acc.Email = txtEmail.Text.Trim();
            acc.Tell = txtTell.Text.Trim();
            acc.DateCreated = dtpDateCreated.Value;

            AccountBL accBL = new AccountBL();
            return accBL.Update(acc);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (InsertAccount() > 0)
            {
                LoadAccountData();
                MessageBox.Show("Thêm tài khoản thành công!");
            }
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateAccount() > 0)
            {
                LoadAccountData();
                MessageBox.Show("Cập nhật tài khoản thành công!");
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                AccountBL accBL = new AccountBL();
                if (accBL.Delete(accCurrent) > 0)
                {
                    LoadAccountData();
                    MessageBox.Show("Xóa tài khoản thành công!");
                }
                else
                    MessageBox.Show("Xóa thất bại!");
            }
        }
    }
}
