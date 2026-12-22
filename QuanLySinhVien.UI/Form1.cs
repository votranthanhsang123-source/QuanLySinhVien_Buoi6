using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _studentService = new StudentService();
        private bool _dangTai = false;

        public Form1()
        {
            InitializeComponent();

            Load -= Form1_Load;
            Load += Form1_Load;
            dgvSinhVien.SelectionChanged -= dgvSinhVien_SelectionChanged;
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
            dgvSinhVien.CellClick -= dgvSinhVien_CellClick;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            
        }

        // ===== ComboBox: các lớp từ SQL Server =====
        private async Task TaiDanhSachLop()
        {
            cboLop.DisplayMember = "Name";
            cboLop.ValueMember = "Id";
            cboLop.DataSource = await _studentService.LayDanhSachLopAsync();
            cboLop.SelectedIndex = -1;
        }

        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                _dangTai = true;
                List<Student> danhSach = await _studentService.LayDanhSachAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSach;
                dgvSinhVien.Columns["ClassId"].Visible = false;
                dgvSinhVien.Columns["Class"].HeaderText = "Lớp";

                lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                _dangTai = false;
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();
        }

        // ===== Chọn dòng -> đổ lên ô nhập =====
        private void HienLenONhap()
        {
            if (_dangTai) return;
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
                if (sv.ClassId != null)
                    cboLop.SelectedValue = sv.ClassId.Value;
                else
                    cboLop.SelectedIndex = -1;
            }
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e) => HienLenONhap();
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e) => HienLenONhap();

        private void XoaONhap()
        {
            txtHoTen.Clear();
            txtDiem.Clear();
            cboLop.SelectedIndex = -1;
        }

        // ===== CREATE =====
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                await _studentService.ThemSinhVienAsync(txtHoTen.Text, diem, cboLop.SelectedValue as int?);

                await TaiDanhSach();
                XoaONhap();
                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);   // lỗi validate từ BLL
            }
        }

        // ===== UPDATE =====
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                var svMoi = new Student
                {
                    Id = svDangChon.Id,
                    FullName = txtHoTen.Text,
                    Grade = diemMoi,
                    ClassId = cboLop.SelectedValue as int?
                };
                await _studentService.SuaSinhVienAsync(svMoi);

                await TaiDanhSach();
                lblTrangThai.Text = "Đã cập nhật sinh viên!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ===== DELETE =====
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }
            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (ketQua != DialogResult.Yes) return;

            try
            {
                await _studentService.XoaSinhVienAsync(svDangChon.Id);

                await TaiDanhSach();
                XoaONhap();
                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ===== Lọc sinh viên đạt =====
        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                _dangTai = true;
                List<Student> ketQua = await _studentService.LocSinhVienDatAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = ketQua;
                dgvSinhVien.Columns["ClassId"].Visible = false;
                dgvSinhVien.Columns["Class"].HeaderText = "Lớp";

                lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                _dangTai = false;
            }
        }
    }
}