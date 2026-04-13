using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTNT5._1
{
    public partial class FrmHOADON : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        public FrmHOADON()
        {
            InitializeComponent();
        }

        private void FrmHOADON_Load(object sender, EventArgs e)
        {
           
            dgvHoaDon.DataSource = db.GetData("SELECT * FROM HOADON");

            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
            cbMaVe.DataSource = db.GetData("SELECT * FROM VETAU");
            cbMaVe.DisplayMember = "MAVE";
            cbMaVe.ValueMember = "MAVE";

            
            cbHTTT.Items.Add("Tien mat");
            cbHTTT.Items.Add("Chuyen khoan");

            
            cbTrangThai.Items.Add("Chua thanh toan");
            cbTrangThai.Items.Add("Da thanh toan");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = $"INSERT INTO HOADON VALUES('{txtMaHD.Text}', '{cbMaVe.SelectedValue}', '{dtNgayLap.Value:yyyy-MM-dd HH:mm:ss}', N'{cbHTTT.Text}', N'{cbTrangThai.Text}')";

            try
            {
                db.Execute(sql);
                FrmHOADON_Load(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = $"UPDATE HOADON SET MAVE='{cbMaVe.SelectedValue}', NGAYLAP='{dtNgayLap.Value:yyyy-MM-dd HH:mm:ss}', HINHTHUCTT=N'{cbHTTT.Text}', TRANGTHAITT=N'{cbTrangThai.Text}' WHERE MAHD='{txtMaHD.Text}'";

            db.Execute(sql);
            FrmHOADON_Load(null, null);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = $"DELETE FROM HOADON WHERE MAHD='{txtMaHD.Text}'";
            db.Execute(sql);
            FrmHOADON_Load(null, null);
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaHD.Text = dgvHoaDon.Rows[e.RowIndex].Cells[0].Value.ToString();
            cbMaVe.SelectedValue = dgvHoaDon.Rows[e.RowIndex].Cells[1].Value.ToString();
            dtNgayLap.Value = Convert.ToDateTime(dgvHoaDon.Rows[e.RowIndex].Cells[2].Value);
            cbHTTT.Text = dgvHoaDon.Rows[e.RowIndex].Cells[3].Value.ToString();
            cbTrangThai.Text = dgvHoaDon.Rows[e.RowIndex].Cells[4].Value.ToString();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaHD.Clear();
            cbHTTT.SelectedIndex = -1;
            cbTrangThai.SelectedIndex = -1;
        }
    }
}
