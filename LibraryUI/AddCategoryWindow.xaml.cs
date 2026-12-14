using System.Windows;
using LibraryBL;
using LibraryDAL;

namespace LibraryUI
{
    public partial class AddCategoryWindow : Window
    {
        public AddCategoryWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("נא להזין שם קטגוריה");
                return;
            }

            Category newCat = new Category
            {
                Name = txtCategoryName.Text
            };

            new CategoryBL().AddNew(newCat);
            MessageBox.Show("הקטגוריה נוספה בהצלחה!");
            this.Close();
        }
    }
}