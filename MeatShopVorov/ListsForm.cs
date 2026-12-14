using MeatShopVorov.ListsForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeatShopVorov
{
    public partial class ListsForm : Form
    {
        public ListsForm()
        {
            InitializeComponent();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ListsForm_Load(object sender, EventArgs e)
        {

        }

        private void SupplierButt_Click(object sender, EventArgs e)
        {
            SupplierForm SuppiForm = new SupplierForm();
            SuppiForm.ShowDialog();
        }

        private void ProductButt_Click(object sender, EventArgs e)
        {
            ProductForm ProdForm = new ProductForm();
            ProdForm.ShowDialog();
        }

        private void ProdCategButt_Click(object sender, EventArgs e)
        {
            ProductCategoryForm ProdCategForm = new ProductCategoryForm();
            ProdCategForm.ShowDialog();
        }

        private void WriteOffButt_Click(object sender, EventArgs e)
        {
            WriteOffForm f = new WriteOffForm();
            f.ShowDialog();
        }
    }
}
