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
    public partial class FrmKHACHHANG : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        public FrmKHACHHANG()
        {
            InitializeComponent();
        }

        private void FrmKHACHHANG_Load(object sender, EventArgs e)
        {
            dgvKH.DataSource = db.GetData("SELECT * FROM KHACHHANG");

            dgvKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = $"INSERT INTO KHACHHANG VALUES('{txtMaKH.Text}', N'{txtTenKH.Text}', '{txtCCCD.Text}', '{txtSDT.Text}', '{txtEmail.Text}', N'{txtDiaChi.Text}')";

            try
            {
                db.Execute(sql);
                FrmKHACHHANG_Load(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = $"DELETE FROM KHACHHANG WHERE MAKH = '{txtMaKH.Text}'";
            db.Execute(sql);
            FrmKHACHHANG_Load(null, null);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = $"UPDATE KHACHHANG SET HOTEN=N'{txtTenKH.Text}', CCCD='{txtCCCD.Text}', SDT='{txtSDT.Text}', EMAIL='{txtEmail.Text}', DIACHI=N'{txtDiaChi.Text}' WHERE MAKH='{txtMaKH.Text}'";
            db.Execute(sql);
            FrmKHACHHANG_Load(null, null);
        }

        private void dgvKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaKH.Text = dgvKH.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtTenKH.Text = dgvKH.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtCCCD.Text = dgvKH.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtSDT.Text = dgvKH.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtEmail.Text = dgvKH.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtDiaChi.Text = dgvKH.Rows[e.RowIndex].Cells[5].Value.ToString();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
        }

    }
}
