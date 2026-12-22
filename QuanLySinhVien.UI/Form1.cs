using QuanLySinhVien.BLL;

namespace maixuansinh_24800600827
{
    public partial class Form1 : Form
    {
        private readonly StudentService _studentService = new StudentService();
        private bool _dangTai = false;

        private class StudentRow
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
            public double Grade { get; set; }
            public int ClassId { get; set; }
            public string ClassName { get; set; } = "";
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Sẵn sàng. Bấm \"Tải lại danh sách\" để xem sinh viên.";
            lblTrangThai.ForeColor = Color.Black;
            await TaiDanhSachLop();
        }

        private async Task TaiDanhSachLop()
        {
            try
            {
                var dsLop = await _studentService.LayDanhSachLopAsync();

                cboClass.DataSource = null;
                cboClass.DisplayMember = "Name";
                cboClass.ValueMember = "Id";
                cboClass.DataSource = dsLop;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi tải lớp: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private void HienThiLenLuoi(IEnumerable<dynamic> danhSach)
        {
            List<StudentRow> rows = danhSach.Select(sv => new StudentRow
            {
                Id = sv.Id,
                FullName = sv.FullName,
                Grade = sv.Grade,
                ClassId = sv.ClassId,
                ClassName = sv.Class != null ? sv.Class.Name : ""
            }).ToList();

            _dangTai = true;
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = rows;

            if (dgvSinhVien.Columns["Id"] != null) dgvSinhVien.Columns["Id"].HeaderText = "Mã SV";
            if (dgvSinhVien.Columns["FullName"] != null) dgvSinhVien.Columns["FullName"].HeaderText = "Họ tên";
            if (dgvSinhVien.Columns["Grade"] != null) dgvSinhVien.Columns["Grade"].HeaderText = "Điểm";
            if (dgvSinhVien.Columns["ClassName"] != null) dgvSinhVien.Columns["ClassName"].HeaderText = "Lớp";
            if (dgvSinhVien.Columns["ClassId"] != null) dgvSinhVien.Columns["ClassId"].Visible = false;

            dgvSinhVien.ClearSelection();
            dgvSinhVien.CurrentCell = null;
            _dangTai = false;
        }

        private async Task TaiDanhSach()
        {
            try
            {
                var danhSach = await _studentService.LayDanhSachAsync();
                HienThiLenLuoi(danhSach);
                txtHoTen.Clear();
                txtDiem.Clear();
                lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangTai) return;

            if (dgvSinhVien.CurrentRow?.DataBoundItem is StudentRow sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
                cboClass.SelectedValue = sv.ClassId;
            }
        }

        private async void btnThem_Click_1(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            if (cboClass.SelectedValue is not int classId)
            {
                MessageBox.Show("Vui lòng chọn lớp (hoặc thêm dữ liệu vào bảng Classes trước)!");
                return;
            }

            try
            {
                await _studentService.ThemSinhVienAsync(txtHoTen.Text, diem, classId);

                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not StudentRow svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            if (cboClass.SelectedValue is not int classIdMoi)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                await _studentService.SuaSinhVienAsync(svDangChon.Id, txtHoTen.Text, diemMoi, classIdMoi);

                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not StudentRow svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            try
            {
                await _studentService.XoaSinhVienAsync(svDangChon.Id);

                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                var ketQua = await _studentService.LayDanhSachDatAsync();
                HienThiLenLuoi(ketQua);
                lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private void label3_Click_1(object sender, EventArgs e) { }

        private void cboClass_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}