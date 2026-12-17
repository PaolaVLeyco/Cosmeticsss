using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class product : Form
    {
        public product()
        {
            InitializeComponent();

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Rows.Add("PRD-001", "lipstick", "Maybelline", "Lips", 299, 20);
            dataGridView1.Rows.Add("PRD-002", "Foundation", "L'Oreal", "Face", 550, 15);
            dataGridView1.Rows.Add("PRd-003", "Powder", "MAC", "Face", 480, 12);
            dataGridView1.Rows.Add("PRD-004", "Mascara", "Maybelline", "Eyes", 320, 25);
            dataGridView1.Rows.Add("PRD-005", "Blush", "NARS", "Cheeks", 450, 18);
            dataGridView1.Rows.Add("PRD-006", "Concealer", "Fenty", "Face", 500, 10);

        }

        //CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (ProductModal modal = new ProductModal())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Rows.Add(
                        modal.ProdId,
                        modal.ProdName,
                        modal.ProdBrand,
                        modal.ProdCategory,
                        modal.ProdPrice,
                        modal.ProdQty
                        );
                }
            }
        }


        //UPDATE
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please click a product first.");
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;

            using (ProductModal modal = new ProductModal(
                row.Cells[0].Value?.ToString(),
                row.Cells[1].Value?.ToString(),
                row.Cells[2].Value?.ToString(),
                row.Cells[3].Value?.ToString(),
                row.Cells[4].Value?.ToString(),
                row.Cells[5].Value?.ToString()))
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    row.Cells[0].Value = modal.ProdId;
                    row.Cells[1].Value = modal.ProdName;
                    row.Cells[2].Value = modal.ProdBrand;
                    row.Cells[3].Value = modal.ProdCategory;
                    row.Cells[4].Value = modal.ProdPrice;
                    row.Cells[5].Value = modal.ProdQty;


                }
            }
        }

        //DELETE
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please click a product row to delete.");
                return;

            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Delete Product",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (confirm == DialogResult.Yes)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }


        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e);
        
        

    }
}
