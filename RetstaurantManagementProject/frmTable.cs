using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;


namespace RetstaurantManagementProject
{
    public partial class frmTable : Form
    {
        List<Table> listTable = new List<Table>();
        Table tableCurrent = new Table();
        public frmTable()
        {
            InitializeComponent();
            LoadTableDataToListView();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtCapacity.Text = "0";
            chkStatus.Checked = false;
        }

        private void LoadTableDataToListView()
        {
            TableBL tableBL = new TableBL();
            listTable = tableBL.GetAll();
            int count = 1;
            lsvTable.Items.Clear();

            foreach (Table table in listTable)
            {
                ListViewItem item = lsvTable.Items.Add(count.ToString());
                item.SubItems.Add(table.Name);
                item.SubItems.Add(table.Status ? "Có người" : "Trống");
                item.SubItems.Add(table.Capacity.ToString());
                count++;
            }
        }

        private void lsvTable_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvTable.Items.Count; i++)
            {
                if (lsvTable.Items[i].Selected)
                {
                    tableCurrent = listTable[i];
                    txtName.Text = tableCurrent.Name;
                    txtCapacity.Text = tableCurrent.Capacity.ToString();
                    chkStatus.Checked = tableCurrent.Status;
                }
            }
        }

        private int InsertTable()
        {
            Table table = new Table();
            table.ID = 0;
            if (txtName.Text == "" || txtCapacity.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bàn");
                return -1;
            }

            table.Name = txtName.Text;
            int capacity = 0;
            int.TryParse(txtCapacity.Text, out capacity);
            table.Capacity = capacity;
            table.Status = chkStatus.Checked;

            TableBL tableBL = new TableBL();
            return tableBL.Insert(table);
        }

        private int UpdateTable()
        {
            Table table = tableCurrent;
            if (txtName.Text == "" || txtCapacity.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bàn");
                return -1;
            }

            table.Name = txtName.Text;
            int capacity = 0;
            int.TryParse(txtCapacity.Text, out capacity);
            table.Capacity = capacity;
            table.Status = chkStatus.Checked;

            TableBL tableBL = new TableBL();
            return tableBL.Update(table);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            int result = InsertTable();
            if (result > 0)
            {
                LoadTableDataToListView();
                MessageBox.Show("Thêm bàn thành công!");
            }
            else
            {
                MessageBox.Show("Thêm bàn thất bại!");
            }
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            int result = UpdateTable();
            if (result > 0)
            {
                LoadTableDataToListView();
                MessageBox.Show("Cập nhật bàn thành công!");
            }
            else
            {
                MessageBox.Show("Cập nhật bàn thất bại!");
            }
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa bàn này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                TableBL tableBL = new TableBL();
                if (tableBL.Delete(tableCurrent) > 0)
                {
                    LoadTableDataToListView();
                    MessageBox.Show("Xóa bàn thành công!");
                }
                else
                {
                    MessageBox.Show("Xóa bàn thất bại!");
                }
            }
        }
    }
}
