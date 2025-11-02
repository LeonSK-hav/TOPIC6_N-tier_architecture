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
    public partial class frmFood : Form
    {
        List<Category> listCategory = new List<Category>();
        List<Food> listFood = new List<Food>();
        Food foodCurrent = new Food();
        public frmFood()
        {
            InitializeComponent();
            LoadCategory();
            LoadFoodDataToListView();
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtPrice.Text = "0";
            txtUnit.Text = "";
            txtNotes.Text = "";
            if (cbbCategory.Items.Count > 0)
            {
                cbbCategory.SelectedIndex = 0;
            }
        }

        private void LoadCategory()
        {
            CategoryBL categoryBL = new CategoryBL();
            listCategory = categoryBL.GetAll();
            cbbCategory.DataSource = listCategory;
            cbbCategory.ValueMember = "ID";
            cbbCategory.DisplayMember = "Name";
        }

        public void LoadFoodDataToListView()
        {
            FoodBL foodBL = new FoodBL();
            listFood = foodBL.GetAll();
            int count = 1;
            lsvFood.Items.Clear();

            foreach (Food food in listFood)
            {
                ListViewItem item = lsvFood.Items.Add(count.ToString());
                item.SubItems.Add(food.Name);
                item.SubItems.Add(food.Unit);
                item.SubItems.Add(food.Price.ToString());
                string foodName = listCategory.Find(x=> x.ID == food.FoodCategoryID).Name;
                item.SubItems.Add(foodName);
                item.SubItems.Add(food.Notes);
                count++;
            }
        }

        private void lsvFood_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lsvFood.Items.Count; i++)
            {
                if (lsvFood.Items[i].Selected)
                {
                    foodCurrent = listFood[i];
                    txtName.Text = foodCurrent.Name;
                    txtUnit.Text = foodCurrent.Unit;
                    txtPrice.Text = foodCurrent.Price.ToString();
                    txtNotes.Text = foodCurrent.Notes;
                    cbbCategory.SelectedIndex = listCategory.FindIndex(x => x.ID == foodCurrent.FoodCategoryID);
                }
            }
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            int result = UpdateFood();
            if (result > 0)
            {
                LoadFoodDataToListView();
                MessageBox.Show("Data updated successfully");
            }
            else
            {
                MessageBox.Show("Data update failed");
            }
        }

        public int UpdateFood()
        {
            //Declare Food object and get current object
            Food food = foodCurrent;
            // Check if other input fields are empty
            if (txtName.Text == "" || txtUnit.Text == "" || txtPrice.Text == "")
                MessageBox.Show("No data entered for the cells, please re-enter");
            else
            {
                //Get Name, Unit, and Notes values ​​when user edits
                food.Name = txtName.Text;
                food.Unit = txtUnit.Text;
                food.Notes = txtNotes.Text;
                //The price value is a numeric value so we need to catch errors when the user enters an incorrect value
                int price = 0;
                try
                {
                    // Convert value from text type to int type
                    price = int.Parse(txtPrice.Text);
                }
                catch
                {
                    // If false, assign value = 0
                    price = 0;
                }
                food.Price = price;
                // FoodCategoryID value is taken from ComboBox
                food.FoodCategoryID = int.Parse(cbbCategory.SelectedValue.ToString());
                // Declare FoodBL object from Business layer
                FoodBL foodBL = new FoodBL();
                // Update data in the table
                return foodBL.Update(food);

            }

            return -1;
        }
        public int InsertFood()
        {
            //Declare Food object from DataAccess layer
            Food food = new Food();
            food.ID = 0;
            // Check if other input fields are empty
            if (txtName.Text == "" || txtUnit.Text == "" || txtPrice.Text == "")
                MessageBox.Show("No data entered for the cells, please re-enter");
            else
            {
                //Get Name, Unit, and Notes values ​​from user input
                food.Name = txtName.Text;
                food.Unit = txtUnit.Text;
                food.Notes = txtNotes.Text;
                // The price value is a numeric value so we need to catch errors when the user enters an incorrect value
                int price = 0;
                try
                {
                    // Try to get value
                    price = int.Parse(txtPrice.Text);
                }
                catch
                {
                    // If false, assign value = 0
                    price = 0;
                }
                food.Price = price;
                // FoodCategoryID value is taken from ComboBox
                food.FoodCategoryID = int.Parse(cbbCategory.SelectedValue.ToString());
                // Declare FoodBL object from Business layer
                FoodBL foodBL= new FoodBL();
                // Insert data into the table
                return foodBL.Insert(food);
            }
            return -1;
        }
        private void cmdAdd_Click(object sender, EventArgs e)
        {
            int result = InsertFood();
            if (result > 0)
            {
                LoadFoodDataToListView();
                MessageBox.Show("Data inserted successfully");
            }
            else
            {
                MessageBox.Show("Data insertion failed");
            }
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this food item?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                FoodBL foodBL = new FoodBL();
                if (foodBL.Delete(foodCurrent) > 0)
                {
                    LoadFoodDataToListView();
                    MessageBox.Show("Data deleted successfully");
                }
                else
                {
                    MessageBox.Show("Data deletion failed");
                }
            }

        }

       
    }
}
