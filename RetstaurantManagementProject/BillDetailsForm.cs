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
    public partial class BillDetailsForm : Form
    {
        List<BillDetails> listDetails = new List<BillDetails>();
        List<Bills> listBills = new List<Bills>();
        List<Food> listFoods = new List<Food>();
        BillDetails detailCurrent = new BillDetails();

        public BillDetailsForm()
        {
            InitializeComponent();
            LoadInvoiceData();
            LoadFoodData();
            LoadDetailsDataToListView();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = "1";
            if (cbbInvoice.Items.Count > 0) cbbInvoice.SelectedIndex = 0;
            if (cbbFood.Items.Count > 0) cbbFood.SelectedIndex = 0;
        }

        private void LoadInvoiceData()
        {
            BillsBL billBL = new BillsBL();
            listBills = billBL.GetAll();
            cbbInvoice.DataSource = listBills;
            cbbInvoice.ValueMember = "ID";
            cbbInvoice.DisplayMember = "Name";
        }

        private void LoadFoodData()
        {
            FoodBL foodBL = new FoodBL();
            listFoods = foodBL.GetAll();
            cbbFood.DataSource = listFoods;
            cbbFood.ValueMember = "ID";
            cbbFood.DisplayMember = "Name";
        }

        private void LoadDetailsDataToListView()
        {
            BillDetailsBL detailBL = new BillDetailsBL();
            listDetails = detailBL.GetAll();
            lsvDetails.Items.Clear();
            int count = 1;

            foreach (BillDetails d in listDetails)
            {
                ListViewItem item = lsvDetails.Items.Add(count.ToString());
                string billName = listBills.Find(x => x.ID == d.InvoiceID)?.Name ?? "";
                string foodName = listFoods.Find(x => x.ID == d.FoodID)?.Name ?? "";
                item.SubItems.Add(billName);
                item.SubItems.Add(foodName);
                item.SubItems.Add(d.Quantity.ToString());
                count++;
            }
        }

        private void lsvDetails_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvDetails.Items.Count; i++)
            {
                if (lsvDetails.Items[i].Selected)
                {
                    detailCurrent = listDetails[i];
                    cbbInvoice.SelectedValue = detailCurrent.InvoiceID;
                    cbbFood.SelectedValue = detailCurrent.FoodID;
                    txtQuantity.Text = detailCurrent.Quantity.ToString();
                }
            }
        }

        private int InsertDetail()
        {
            BillDetails detail = new BillDetails
            {
                ID = 0,
                InvoiceID = (int)cbbInvoice.SelectedValue,
                FoodID = (int)cbbFood.SelectedValue,
                Quantity = int.TryParse(txtQuantity.Text, out var q) ? q : 1
            };

            BillDetailsBL detailBL = new BillDetailsBL();
            return detailBL.Insert(detail);
        }

        private int UpdateDetail()
        {
            BillDetails detail = detailCurrent;
            detail.InvoiceID = (int)cbbInvoice.SelectedValue;
            detail.FoodID = (int)cbbFood.SelectedValue;
            detail.Quantity = int.TryParse(txtQuantity.Text, out var q) ? q : 1;

            BillDetailsBL detailBL = new BillDetailsBL();
            return detailBL.Update(detail);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (InsertDetail() > 0)
            {
                LoadDetailsDataToListView();
                MessageBox.Show("Thêm chi tiết hóa đơn thành công!");
            }
            else
                MessageBox.Show("Thêm chi tiết thất bại!");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateDetail() > 0)
            {
                LoadDetailsDataToListView();
                MessageBox.Show("Cập nhật chi tiết thành công!");
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa chi tiết này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                BillDetailsBL detailBL = new BillDetailsBL();
                if (detailBL.Delete(detailCurrent) > 0)
                {
                    LoadDetailsDataToListView();
                    MessageBox.Show("Xóa thành công!");
                }
                else
                    MessageBox.Show("Xóa thất bại!");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lsvDetails_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbbFood_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbbInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
