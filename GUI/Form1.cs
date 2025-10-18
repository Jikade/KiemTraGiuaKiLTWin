using BUS;
using DAL.Models;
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
    public partial class frmMain : Form
    {
        private readonly TrangThaiService ttService = new TrangThaiService();
        private readonly DiaPhuongService dpService = new DiaPhuongService();

        private bool sortDescending = true;

        public frmMain()
        {
            InitializeComponent();
        }

        

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadTrangThaiCombobox();
            LoadGrid();
            // set default selection first item
            if (cmbTrangThaiInGroup.Items.Count > 0) cmbTrangThaiInGroup.SelectedIndex = 0;
            // optional: set key preview to capture F1/F2
            this.KeyPreview = true;
        }

        private void LoadTrangThaiCombobox()
        {
            var list = ttService.GetAll();
            cmbTrangThaiInGroup.DataSource = new List<TrangThai>(list);
            cmbTrangThaiInGroup.DisplayMember = "TenTT";
            cmbTrangThaiInGroup.ValueMember = "MaTT";
            cmbTrangThaiInGroup.SelectedIndex = 0;

            // group combobox inside group: same data
            cmbTrangThaiInGroup.DataSource = new List<TrangThai>(list);
            cmbTrangThaiInGroup.DisplayMember = "TenTT";
            cmbTrangThaiInGroup.ValueMember = "MaTT";
            cmbTrangThaiInGroup.SelectedIndex = 0;
        }

        private void LoadGrid()
        {
            var list = dpService.GetAllIncludeTrangThai();
            BindGrid(list);
        }

        private void BindGrid(List<DiaPhuong> list)
        {
            dgvDiaPhuong.Rows.Clear();
            foreach (var dp in list)
            {
                int idx = dgvDiaPhuong.Rows.Add();
                dgvDiaPhuong.Rows[idx].Cells["colMaDP"].Value = dp.MaDP;
                dgvDiaPhuong.Rows[idx].Cells["colTenDP"].Value = dp.TenDP;
                dgvDiaPhuong.Rows[idx].Cells["colSoCa"].Value = dp.SoCaNhiemMoi;
                dgvDiaPhuong.Rows[idx].Cells["colTrangThai"].Value = dp.TrangThai?.TenTT;
                dgvDiaPhuong.Rows[idx].Tag = dp; // store object
            }
            //lblCount.Text = dgvDiaPhuong.Rows.Count.ToString();
        }

        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDiaPhuong.Rows[e.RowIndex];
            var dp = row.Tag as DiaPhuong;
            if (dp == null) return;

            txtMaDP.Text = dp.MaDP;
            txtTenDP.Text = dp.TenDP;
            txtSoCa.Text = dp.SoCaNhiemMoi.ToString();
            cmbTrangThaiInGroup.SelectedValue = dp.MaTT;
        }

        private void ResetInputs()
        {
            txtMaDP.Clear();
            txtTenDP.Clear();
            txtSoCa.Text = "0";
            if (cmbTrangThaiInGroup.Items.Count > 0) cmbTrangThaiInGroup.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                string ma = txtMaDP.Text.Trim();
                string ten = txtTenDP.Text.Trim();
                if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(txtSoCa.Text))
                    throw new Exception("Vui lòng nhập đầy đủ thông tin!");

                if (ma.Length != 3) throw new Exception("Mã ĐP phải là 3 kí tự!");
                if (!int.TryParse(txtSoCa.Text.Trim(), out int soca) || soca < 0)
                    throw new Exception("Số ca nhiễm phải là số >= 0!");

                int matt = Convert.ToInt32(cmbTrangThaiInGroup.SelectedValue);

                var dp = new DiaPhuong
                {
                    MaDP = ma,
                    TenDP = ten,
                    SoCaNhiemMoi = soca,
                    MaTT = matt
                };

                // Check exists
                var exist = dpService.GetById(ma);
                if (exist != null) throw new Exception("Mã địa phương đã tồn tại!");

                dpService.Add(dp);
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaDP.Text.Trim();
                if (string.IsNullOrEmpty(ma)) { MessageBox.Show("Vui lòng nhập mã địa phương cần sửa!"); return; }

                var existing = dpService.GetById(ma);
                if (existing == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin địa phương", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // gather new values
                string ten = txtTenDP.Text.Trim();
                if (string.IsNullOrEmpty(ten)) throw new Exception("Tên ĐP không được rỗng!");
                if (!int.TryParse(txtSoCa.Text.Trim(), out int soCa) || soCa < 0) throw new Exception("Số ca nhiễm phải >= 0!");
                int newMaTT = Convert.ToInt32(cmbTrangThaiInGroup.SelectedValue);

                // if status changed, confirm
                int oldMaTT = existing.MaTT;
                if (oldMaTT != newMaTT)
                {
                    string oldName = ttService.GetById(oldMaTT)?.TenTT ?? oldMaTT.ToString();
                    string newName = ttService.GetById(newMaTT)?.TenTT ?? newMaTT.ToString();

                    var dr = MessageBox.Show($"Địa phương có sự thay đổi về trạng thái từ {oldName} -> {newName}. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr != DialogResult.Yes) return;
                }

                // update
                var dp = new DiaPhuong
                {
                    MaDP = ma,
                    TenDP = ten,
                    SoCaNhiemMoi = soCa,
                    MaTT = newMaTT
                };
                dpService.Update(dp);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuSortCases_Click(object sender, EventArgs e)
        {
            sortDescending = !sortDescending;
            var list = dpService.GetSortedByCases(sortDescending);
            BindGrid(list);
        }

        private void mnuGroupRisk_Click(object sender, EventArgs e)
        {
            var list = dpService.GetNonNormal();
            BindGrid(list);
        }

        private void mnuExit_Click(object sender, EventArgs e) => this.Close();

        private void btnReset_Click(object sender, EventArgs e) => ResetInputs();

        private void mnuReport_Click(object sender, EventArgs e)
        {
            var frm = new frmReport();
            frm.ShowDialog();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                mnuSortCases_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F2)
            {
                mnuGroupRisk_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == (Keys.Control | Keys.R))
            {
                mnuReport_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
