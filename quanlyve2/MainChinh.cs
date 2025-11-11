using quanlyve2.NutDatVePhim;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using quanlyve2.PhanDangNhapDangKy;

namespace quanlyve2
{
    public partial class MainChinh : Form
    {
        public MainChinh()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            NutDatVe5 nutDatVe5 = new NutDatVe5();
            nutDatVe5.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. "Vứt bỏ" Token (Đây là hành động đăng xuất)
            GlobalToken.Token = null;

            // 2. Mở lại Form Đăng nhập
            DangNhap formDangNhap = new DangNhap();
            formDangNhap.Show();

            // 3. Đóng Form Main này lại
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NutDatVe1 fnutDatVe1 = new NutDatVe1();
            fnutDatVe1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            NutDatVe2 fn = new NutDatVe2();
            fn.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            NutDatVe3 fn1 = new NutDatVe3();
            fn1.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            NutDatVe4 nutDatVe4 = new NutDatVe4();
            nutDatVe4.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            NutDatVe6 fn = new NutDatVe6();
            fn.ShowDialog();
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {

        }
    }
}
