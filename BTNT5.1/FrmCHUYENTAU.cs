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
    public partial class FrmCHUYENTAU : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        public FrmCHUYENTAU()
        {
            InitializeComponent();
        }

        private void FrmCHUYENTAU_Load(object sender, EventArgs e)
        {
            dgvChuyenTau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
            cbTau.DataSource = db.GetData("SELECT * FROM TAU");
            cbTau.DisplayMember = "TENTAU";
            cbTau.ValueMember = "MATAU";

            
            cbGaDi.DataSource = db.GetData("SELECT * FROM GATAU");
            cbGaDi.DisplayMember = "TENGA";
            cbGaDi.ValueMember = "MAGA";

            
            cbGaDen.DataSource = db.GetData("SELECT * FROM GATAU");
            cbGaDen.DisplayMember = "TENGA";
            cbGaDen.ValueMember = "MAGA";

            
            cbTrangThai.Items.Add("Chua chay");
            cbTrangThai.Items.Add("Da chay");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = $"INSERT INTO CHUYENTAU VALUES('{txtMaChuyen.Text}', '{cbTau.SelectedValue}', '{cbGaDi.SelectedValue}', '{cbGaDen.SelectedValue}', '{dtNgay.Value:yyyy-MM-dd}', '06:00', '18:00', N'{cbTrangThai.Text}')";

            try
            {
                db.Execute(sql);
                FrmCHUYENTAU_Load(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = $"DELETE FROM CHUYENTAU WHERE MACHUYEN = '{txtMaChuyen.Text}'";
            db.Execute(sql);
            FrmCHUYENTAU_Load(null, null);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = $"UPDATE CHUYENTAU SET MATAU='{cbTau.SelectedValue}', MAGADI='{cbGaDi.SelectedValue}', MAGADEN='{cbGaDen.SelectedValue}', NGAYCHAY='{dtNgay.Value:yyyy-MM-dd}', TRANGTHAI=N'{cbTrangThai.Text}' WHERE MACHUYEN='{txtMaChuyen.Text}'";

            db.Execute(sql);
            FrmCHUYENTAU_Load(null, null);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaChuyen.Clear();
            cbTrangThai.SelectedIndex = -1;
        }

        private void dgvChuyenTau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvChuyenTau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaChuyen.Text = dgvChuyenTau.Rows[e.RowIndex].Cells[0].Value.ToString();

            cbTau.SelectedValue = dgvChuyenTau.Rows[e.RowIndex].Cells[1].Value.ToString();
            cbGaDi.SelectedValue = dgvChuyenTau.Rows[e.RowIndex].Cells[2].Value.ToString();
            cbGaDen.SelectedValue = dgvChuyenTau.Rows[e.RowIndex].Cells[3].Value.ToString();

            dtNgay.Value = Convert.ToDateTime(dgvChuyenTau.Rows[e.RowIndex].Cells[4].Value);

            cbTrangThai.Text = dgvChuyenTau.Rows[e.RowIndex].Cells[7].Value.ToString();
        }
    }
}
