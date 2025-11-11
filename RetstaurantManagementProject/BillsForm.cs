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
    public partial class BillsForm : Form
    {
        List<Bills> listBill = new List<Bills>();
        List<Table> listTable = new List<Table>();
        Bills billCurrent = new Bills();

        public BillsForm()
        {
            InitializeComponent();
            LoadTableData();
            LoadBillDataToListView();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtAmount.Text = "0";
            txtDiscount.Text = "0";
            txtTax.Text = "0";
            txtAccount.Text = "";
            chkStatus.Checked = false;
            dtpCheckout.Value = DateTime.Now;
            if (cbbTable.Items.Count > 0) cbbTable.SelectedIndex = 0;
        }

        private void LoadTableData()
        {
            TableBL tableBL = new TableBL();
            listTable = tableBL.GetAll();
            cbbTable.DataSource = listTable;
            cbbTable.ValueMember = "ID";
            cbbTable.DisplayMember = "Name";
        }

        private void LoadBillDataToListView()
        {
            BillsBL billBL = new BillsBL();
            listBill = billBL.GetAll();
            lsvBills.Items.Clear();
            int count = 1;

            foreach (Bills bill in listBill)
            {
                ListViewItem item = lsvBills.Items.Add(count.ToString());
                item.SubItems.Add(bill.Name);
                string tableName = listTable.Find(x => x.ID == bill.TableID)?.Name ?? "";
                item.SubItems.Add(tableName);
                item.SubItems.Add(bill.Amount.ToString("N0"));
                item.SubItems.Add(bill.Discount.ToString("N0"));
                item.SubItems.Add(bill.Tax.ToString("N0"));
                item.SubItems.Add(bill.Status ? "Đã thanh toán" : "Chưa thanh toán");
                item.SubItems.Add(bill.CheckoutDate?.ToString("dd/MM/yyyy HH:mm") ?? "");
                item.SubItems.Add(bill.Account);
                count++;
            }
        }

        private void lsvBills_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvBills.Items.Count; i++)
            {
                if (lsvBills.Items[i].Selected)
                {
                    billCurrent = listBill[i];
                    txtName.Text = billCurrent.Name;
                    cbbTable.SelectedValue = billCurrent.TableID;
                    txtAmount.Text = billCurrent.Amount.ToString();
                    txtDiscount.Text = billCurrent.Discount.ToString();
                    txtTax.Text = billCurrent.Tax.ToString();
                    chkStatus.Checked = billCurrent.Status;
                    dtpCheckout.Value = billCurrent.CheckoutDate ?? DateTime.Now;
                    txtAccount.Text = billCurrent.Account;
                }
            }
        }

        private int InsertBill()
        {
            Bills bill = new Bills();
            bill.ID = 0;

            if (txtName.Text == "" || txtAmount.Text == "" || txtAccount.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return -1;
            }

            bill.Name = txtName.Text.Trim();
            bill.TableID = (int)cbbTable.SelectedValue;
            bill.Amount = int.TryParse(txtAmount.Text, out var a) ? a : 0;
            bill.Discount = float.TryParse(txtDiscount.Text, out var d) ? d : 0;
            bill.Tax = float.TryParse(txtTax.Text, out var t) ? t : 0;
            bill.Status = chkStatus.Checked;
            bill.CheckoutDate = dtpCheckout.Value;
            bill.Account = txtAccount.Text.Trim();

            BillsBL billBL = new BillsBL();
            return billBL.Insert(bill);
        }

        private int UpdateBill()
        {
            Bills bill = billCurrent;

            if (txtName.Text == "" || txtAmount.Text == "" || txtAccount.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return -1;
            }

            bill.Name = txtName.Text.Trim();
            bill.TableID = (int)cbbTable.SelectedValue;
            bill.Amount = int.TryParse(txtAmount.Text, out var a) ? a : 0;
            bill.Discount = float.TryParse(txtDiscount.Text, out var d) ? d : 0;
            bill.Tax = float.TryParse(txtTax.Text, out var t) ? t : 0;
            bill.Status = chkStatus.Checked;
            bill.CheckoutDate = dtpCheckout.Value;
            bill.Account = txtAccount.Text.Trim();

            BillsBL billBL = new BillsBL();
            return billBL.Update(bill);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (InsertBill() > 0)
            {
                LoadBillDataToListView();
                MessageBox.Show("Thêm hóa đơn thành công!");
            }
            else
                MessageBox.Show("Thêm hóa đơn thất bại!");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateBill() > 0)
            {
                LoadBillDataToListView();
                MessageBox.Show("Cập nhật hóa đơn thành công!");
            }
            else
                MessageBox.Show("Cập nhật hóa đơn thất bại!");
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                BillsBL billBL = new BillsBL();
                if (billBL.Delete(billCurrent) > 0)
                {
                    LoadBillDataToListView();
                    MessageBox.Show("Xóa hóa đơn thành công!");
                }
                else
                    MessageBox.Show("Xóa hóa đơn thất bại!");
            }
        }
    }
}
