using BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmReport : Form
    {
        private readonly TrangThaiService ttService = new TrangThaiService();
        private readonly DiaPhuongService dpService = new DiaPhuongService();


        public frmReport()
        {
            InitializeComponent();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            var list = dpService.GetAllIncludeTrangThai();
            dgvReport.DataSource = list.Select(d => new
            {
                d.MaDP,
                d.TenDP,
                d.SoCaNhiemMoi,
                TrangThai = d.TrangThai?.TenTT
            }).ToList();
            LoadTrangThai();
        }

        private void LoadTrangThai()
        {
            var list = ttService.GetAll();
            cmbTrangThai.DataSource = list;
            cmbTrangThai.DisplayMember = "TenTT";
            cmbTrangThai.ValueMember = "MaTT";
            cmbTrangThai.SelectedIndex = 0;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                string tenTT = cmbTrangThai.Text;
                lblTrangThai.Text = tenTT;

                int maTT = Convert.ToInt32(cmbTrangThai.SelectedValue);

                var list = dpService.GetAllIncludeTrangThai()
                                    .Where(d => d.MaTT == maTT)
                                    .Select(d => new
                                    {
                                        d.MaDP,
                                        d.TenDP,
                                        d.SoCaNhiemMoi,
                                        TrangThai = d.TrangThai.TenTT
                                    })
                                    .ToList();

                dgvReport.DataSource = list;

                if (list.Count == 0)
                    MessageBox.Show("Không có địa phương nào thuộc trạng thái này!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
