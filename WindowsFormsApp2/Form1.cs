using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnXuatThongTin_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            string ngaySinh = dtpNgaySinh.Value.ToString("dd/MM/yyyy");

            string gioiTinh = "";
            if (radNam.Checked)
            {
                gioiTinh = "Nam";
            }
            else if (radNu.Checked)
            {
                gioiTinh = "Nữ";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soThich = "";
            if (chkTheThao.Checked)
            {
                soThich += "Thể thao, ";
            }
            if (chkPhimAnh.Checked)
            {
                soThich += "Phim ảnh, ";
            }
            if (chkDuLich.Checked)
            {
                soThich += "Du lịch, ";
            }

            if (!string.IsNullOrEmpty(soThich))
            {
                soThich = soThich.TrimEnd(',', ' ');
            }
            else
            {
                soThich = "Không có";
            }

            string thongTinDayDu = $"Họ tên: {hoTen}\n" +
                                   $"Ngày sinh: {ngaySinh}\n" +
                                   $"Giới tính: {gioiTinh}\n" +
                                   $"Sở thích: {soThich}";

            MessageBox.Show(thongTinDayDu, "Thông tin cá nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chkDuLich_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
