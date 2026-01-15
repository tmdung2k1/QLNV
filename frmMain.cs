using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using QLNV.Class;

namespace QLNV
{
    public partial class frmMain: Form
    {
        public static SqlConnection Con;
        private readonly string connectionString = @"Data Source=LAPTOP-8GA3B18K\SQLEXPRESS;Initial Catalog=QLBH_11_TranMinhDung;User ID=sa; Password = 123456";
        public frmMain()
        {
            InitializeComponent();


        }
        public static void Disconnect() //static lass  dùng chung
        {
            if (Con.State == ConnectionState.Open)
            {
                Con.Close();   	//Đóng kết nối
                Con.Dispose(); 	//Giải phóng tài nguyên
                Con = null;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Functions.Connect();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Functions.Disconnect(); //Đóng kết nối
            Application.Exit();
        }
        private void mnuChatlieu_Click(object sender, EventArgs e)
        {
            frmDMChatlieu frmChatlieu = new frmDMChatlieu(); //Khởi tạo đối tượng
            frmChatlieu.ShowDialog(); //Hiển thị
        }

        private void mnuNhanvien_Click(object sender, EventArgs e)
        {
            frmDMNhanvien frmNhanvien = new frmDMNhanvien(); //Khởi tạo đối tượng
            frmNhanvien.ShowDialog(); //Hiển thị
        }

        private void mnuKhachhang_Click(object sender, EventArgs e)
        {
            frmDMKhachhang frmKhachhang = new frmDMKhachhang(); //Khởi tạo đối tượng
            frmKhachhang.Show();
        }

        private void mnuHanghoa_Click(object sender, EventArgs e)
        {
            frmDMHang frmHang = new frmDMHang(); //Khởi tạo đối tượng
            frmHang.Show();
        }

        private void mnuHoadonban_Click(object sender, EventArgs e)
        {
            frmHoadonBan frmHoadonBan = new frmHoadonBan(); //Khởi tạo đối tượng
            frmHoadonBan.Show();
        }

        private void mnuFindHoadon_Click(object sender, EventArgs e)
        {
            frmTimHDBan frmTimHoadonBan = new frmTimHDBan(); //Khởi tạo đối tượng
            frmTimHoadonBan.ShowDialog();
        }
    }
}
