using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlyve2
{
    public partial class NutDatVe1 : Form
    {
        public NutDatVe1()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Báo là Hủy
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Báo là Hủy
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đặt vé thành công!");
            this.DialogResult = DialogResult.OK; // Báo là Thành công
            this.Close();
        }

        private void NutDatVe1_Load(object sender, EventArgs e)
        {

        }
    }
}
