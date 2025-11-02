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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;


namespace RetstaurantManagementProject
{
    public partial class frmCategory : Form
    {
        List<Category> listCategory = new List<Category>();
        Category categoryCurrent = new Category();
        public frmCategory()
        {
            InitializeComponent();
            LoadCategoryDataToListView();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            txtCategoryID.Text = "";
            txtCategoryName.Text = "";
            txtType.Text = "";
        }

        private void frmCategory_Load(object sender, EventArgs e)
        {

        }

        private void LoadCategoryDataToListView()
        {
            CategoryBL categoryBL = new CategoryBL();
            listCategory = categoryBL.GetAll();
            lsvCategory.Items.Clear();

            foreach (Category category in listCategory)
            {
                ListViewItem lvi = new ListViewItem(category.ID.ToString());
                lvi.SubItems.Add(category.Name);
                string type = category.Type == 1 ? "Thức ăn" : "Thức uống";
                lvi.SubItems.Add(type);
                lsvCategory.Items.Add(lvi);
            }
        }

        private void lsvCategory_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listCategory.Count; i++)
            {
                if (lsvCategory.Items[i].Selected)
                {
                    categoryCurrent = listCategory[i];
                    txtCategoryID.Text = categoryCurrent.ID.ToString();
                    txtCategoryName.Text = categoryCurrent.Name;
                    txtType.Text = categoryCurrent.Type == 1 ? "Thức ăn" : "Thức uống";
                }
            }
        }

        public int InsertCategory()
        {
            Category category = new Category();
            category.ID = 0;

            if (txtCategoryName.Text == "" || txtType.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return -1;
            }

            category.Name = txtCategoryName.Text.Trim();
            category.Type = txtType.Text.Trim() == "Thức ăn" ? 1 : 0;



            //  Kiểm tra trùng tên và loại
            if (listCategory.Any(x =>
                x.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)
                && x.Type == category.Type))
            {
                MessageBox.Show("Danh mục này đã tồn tại rồi, vui lòng nhập tên khác!");
                return -1;
            }

            CategoryBL categoryBL = new CategoryBL();
            return categoryBL.Insert(category);
        }


        public int UpdateCategory()
        {
            Category category = new Category();
            if (txtCategoryID.Text == "" || txtType.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return -1;
            }
            category.ID = int.Parse(txtCategoryID.Text.Trim());
            category.Name = txtCategoryName.Text.Trim();
            category.Type = txtType.Text.Trim() == "Thức ăn" ? 1 : 0;
            CategoryBL categoryBL = new CategoryBL();
            return categoryBL.Update(category);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            int result = InsertCategory();
            if (result > 0)
            {
                LoadCategoryDataToListView();
                MessageBox.Show("Thêm danh mục thành công");
            }
            else
            {
                MessageBox.Show("Thêm danh mục thất bại");
            }
        }

         private void cmdUpdate_Click(object sender, EventArgs e)
         {
            int result = UpdateCategory();
            if (result > 0)
            {
                LoadCategoryDataToListView();
                MessageBox.Show("Cập nhật danh mục thành công");
            }
            else
            {
                MessageBox.Show("Cập nhật danh mục thất bại");
            }
         }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CategoryBL categoryBL = new CategoryBL();
                if (categoryBL.Delete(categoryCurrent) > 0)
                {
                    LoadCategoryDataToListView();
                    MessageBox.Show("Xóa danh mục thành công");
                }
                else
                {
                    MessageBox.Show("Xóa danh mục thất bại");
                }
            }
        }
    }
}
