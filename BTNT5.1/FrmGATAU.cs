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
    public partial class FrmGATAU : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        public FrmGATAU()
        {
            InitializeComponent();
        }

        private void FrmGATAU_Load(object sender, EventArgs e)
        {
            dgvGaTau.DataSource = db.GetData("SELECT * FROM GATAU");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = $"INSERT INTO GATAU VALUES ('{txtMaGa.Text}', N'{txtTenGa.Text}', N'{txtDiaChi.Text}', '{txtSDT.Text}')";
            db.Execute(sql);
            FrmGATAU_Load(null, null);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = $"DELETE FROM GATAU WHERE MAGA = '{txtMaGa.Text}'";
            db.Execute(sql);
            FrmGATAU_Load(null, null);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = $"UPDATE GATAU SET TENGA=N'{txtTenGa.Text}', DIACHI=N'{txtDiaChi.Text}', SDT='{txtSDT.Text}' WHERE MAGA='{txtMaGa.Text}'";
            db.Execute(sql);
            FrmGATAU_Load(null, null);
        }

        private void dgvGaTau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaGa.Text = dgvGaTau.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtTenGa.Text = dgvGaTau.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtDiaChi.Text = dgvGaTau.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtSDT.Text = dgvGaTau.Rows[e.RowIndex].Cells[3].Value.ToString();
        }
    }
}
