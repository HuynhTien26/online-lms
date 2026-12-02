using QL_Thi_Trac_Nghiem.BUS;

using QL_Thi_Trac_Nghiem.DTO;
using System;
using System.Collections.Generic;
using System.Data;

using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QL_Thi_Trac_Nghiem.GUI
{
    public partial class FormGiaoVien : Form
    {
        private Label? lblTieuDeChiTietDe;
        public string MaNguoiDungDangNhap = "";
        public string VaiTroDangNhap = "";

        private readonly MonBUS monbus = new MonBUS();
        private string maMonDangChon = "";
        private string maKhoaDangChon = "";
        private bool dangTaiDanhSachMon = false;

        private readonly CauHoiBUS cauhoibus = new CauHoiBUS();
        private string maCHDangChon = "";
        private bool dangTaiDanhSachCauHoi = false;
        private bool dangXemCaNhanCH = false;

        private readonly ExamConfigBUS examConfigBUS = new ExamConfigBUS();
        private readonly AdminBUS adminBUS = new AdminBUS();
        private readonly BaiThiBUS baiThiBUS = new BaiThiBUS();

        private string maMTDangChon = "";
        private bool dangTaiMaTran = false;

        private string maKTDangChon = "";
        private bool dangSuaKyThi = false;
        private bool dangTaiKyThi = false;

        private string maDeDangChon = "";
        private bool dangTaiDeThi = false;
        private ListView? lsvChiTietDeThi;

        private string maKhoaQuanLyDangChon = "";
        private string maLopDangChon = "";
        private bool dangTaiKhoaLop = false;

        private const string MucDoCoBan = "Cơ bản";
        private const string MucDoVanDung = "Vận dụng";
        private const string MucDoNangCao = "Nâng cao";

        public FormGiaoVien(string maND = "", string vaiTro = "Admin")
        {
            InitializeComponent();

            // Áp dụng giao diện đồng bộ (kích thước, font, màu nút, bố cục các tab)
            ApDungGiaoDienDongBo();
            KhoiTaoChucNangHocTap();

            MaNguoiDungDangNhap = maND;
            VaiTroDangNhap = vaiTro;

            

            this.Load -= FormGiaoVien_Load;
            this.Load += FormGiaoVien_Load;

            // Tab 1: Môn học
            btnCapNhatMon.Click -= btnCapNhatMon_Click;
            btnCapNhatMon.Click += btnCapNhatMon_Click;

            btnXoaMon.Click -= btnXoaMon_Click;
            btnXoaMon.Click += btnXoaMon_Click;

            btnLamMoiMon.Click -= btnLamMoiMon_Click;
            btnLamMoiMon.Click += btnLamMoiMon_Click;

            btnTimMon.Click -= btnTimMon_Click;
            btnTimMon.Click += btnTimMon_Click;

            lsvMonHoc.SelectedIndexChanged -= lsvMonHoc_SelectedIndexChanged;
            lsvMonHoc.SelectedIndexChanged += lsvMonHoc_SelectedIndexChanged;

            // Tab 2: Ma trận đề thi
            txtTyLeCoBan.TextChanged -= CapNhatTongTyLeMaTran;
            txtTyLeCoBan.TextChanged += CapNhatTongTyLeMaTran;
            txtTyLeVanDung.TextChanged -= CapNhatTongTyLeMaTran;
            txtTyLeVanDung.TextChanged += CapNhatTongTyLeMaTran;
            txtTyLeNangCao.TextChanged -= CapNhatTongTyLeMaTran;
            txtTyLeNangCao.TextChanged += CapNhatTongTyLeMaTran;

            btnThemMT.Click -= btnThemMT_Click;
            btnThemMT.Click += btnThemMT_Click;
            btnCapNhatMT.Click -= btnCapNhatMT_Click;
            btnCapNhatMT.Click += btnCapNhatMT_Click;
            btnXoaMT.Click -= btnXoaMT_Click;
            btnXoaMT.Click += btnXoaMT_Click;
            lsvMaTran.SelectedIndexChanged -= lsvMaTran_SelectedIndexChanged;
            lsvMaTran.SelectedIndexChanged += lsvMaTran_SelectedIndexChanged;


            btnLamMoiMT.Click -= btnLamMoiMT_Click;
            btnLamMoiMT.Click += btnLamMoiMT_Click;

            // Tab 3: Ngân hàng câu hỏi
            btnThemCH.Click -= btnThemCH_Click;
            btnThemCH.Click += btnThemCH_Click;

            btnCapNhatCH.Click -= btnCapNhatCH_Click;
            btnCapNhatCH.Click += btnCapNhatCH_Click;

            btnXoaCH.Click -= btnXoaCH_Click;
            btnXoaCH.Click += btnXoaCH_Click;

            btnLamMoiCH.Click -= btnLamMoiCH_Click;
            btnLamMoiCH.Click += btnLamMoiCH_Click;

            btnXemTatCaCH.Click -= btnXemTatCaCH_Click;
            btnXemTatCaCH.Click += btnXemTatCaCH_Click;

            btnXemCaNhanCH.Click -= btnXemCaNhanCH_Click;
            btnXemCaNhanCH.Click += btnXemCaNhanCH_Click;

            lsvCauHoi.SelectedIndexChanged -= lsvCauHoi_SelectedIndexChanged;
            lsvCauHoi.SelectedIndexChanged += lsvCauHoi_SelectedIndexChanged;

            btnNhapExcelCH.Click -= btnNhapExcelCH_Click;
            btnNhapExcelCH.Click += btnNhapExcelCH_Click;

            btnTimCH.Click -= btnTimCH_Click;
            btnTimCH.Click += btnTimCH_Click;

            // Tab 4: Quản lý Kỳ thi
            btnThemKT.Click -= btnThemKT_Click;
            btnThemKT.Click += btnThemKT_Click;
            btnCapNhatKT.Click -= btnCapNhatKT_Click;
            btnCapNhatKT.Click += btnCapNhatKT_Click;
            btnXoaKT.Click -= btnXoaKT_Click;
            btnXoaKT.Click += btnXoaKT_Click;
            lsvKyThi.SelectedIndexChanged -= lsvKyThi_SelectedIndexChanged;
            lsvKyThi.SelectedIndexChanged += lsvKyThi_SelectedIndexChanged;

            btnLamMoiKT.Click -= btnLamMoiKT_Click;
            btnLamMoiKT.Click += btnLamMoiKT_Click;

            // Tab 5: Quản lý Đề thi
            btnThemDe.Click -= btnThemDe_Click;
            btnThemDe.Click += btnThemDe_Click;
            btnCapNhatDe.Click -= btnCapNhatDe_Click;
            btnCapNhatDe.Click += btnCapNhatDe_Click;
            btnXoaDe.Click -= btnXoaDe_Click;
            btnXoaDe.Click += btnXoaDe_Click;
            btnDangTaiDe.Click -= btnDangTaiDe_Click;
            btnDangTaiDe.Click += btnDangTaiDe_Click;
            btnXemChiTietDe.Click -= btnXemChiTietDe_Click;
            btnXemChiTietDe.Click += btnXemChiTietDe_Click;
            lsvDeThi.SelectedIndexChanged -= lsvDeThi_SelectedIndexChanged;
            lsvDeThi.SelectedIndexChanged += lsvDeThi_SelectedIndexChanged;

            // Tab Khoa - Lớp
            btnThemKhoa.Click -= btnThemKhoa_Click;
            btnThemKhoa.Click += btnThemKhoa_Click;
            btnCapNhatKhoa.Click -= btnCapNhatKhoa_Click;
            btnCapNhatKhoa.Click += btnCapNhatKhoa_Click;
            btnXoaKhoa.Click -= btnXoaKhoa_Click;
            btnXoaKhoa.Click += btnXoaKhoa_Click;
            lsvKhoa.SelectedIndexChanged -= lsvKhoa_SelectedIndexChanged;
            lsvKhoa.SelectedIndexChanged += lsvKhoa_SelectedIndexChanged;

            btnThemLop.Click -= btnThemLop_Click;
            btnThemLop.Click += btnThemLop_Click;
            btnCapNhatLop.Click -= btnCapNhatLop_Click;
            btnCapNhatLop.Click += btnCapNhatLop_Click;
            btnXoaLop.Click -= btnXoaLop_Click;
            btnXoaLop.Click += btnXoaLop_Click;
            lsvLop.SelectedIndexChanged -= lsvLop_SelectedIndexChanged;
            lsvLop.SelectedIndexChanged += lsvLop_SelectedIndexChanged;

            tabControl1.SelectedIndexChanged -= tabControl1_SelectedIndexChanged;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;

            btnLamMoiKhoa.Click -= btnLamMoiKhoa_Click;
            btnLamMoiKhoa.Click += btnLamMoiKhoa_Click;

            btnLamMoiLop.Click -= btnLamMoiLop_Click;
            btnLamMoiLop.Click += btnLamMoiLop_Click;
        }

        

        private void FormGiaoVien_Load(object sender, EventArgs e)
        {
            
            examConfigBUS.DongBoTrangThaiDeThi();
            PhanQuyenGiaoDien();
            PhanQuyenTaiLieu();
            KhoiTaoTabMonHoc();
            KhoiTaoTabCauHoi();
            KhoiTaoTabMaTran();
            KhoiTaoTabKyThi();
            KhoiTaoTabDeThi();
            if (tabControl1.TabPages.ContainsKey("tabPageKhoaLop"))
                KhoiTaoTabKhoaLop();
        }

        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            txtMaGVDangTai.Text = laAdmin ? "ADMIN" : MaNguoiDungDangNhap;
            txtMaGVDangTai.ReadOnly = true;

            // Tab 3: Chỉ Admin được xem tất cả câu hỏi; GV chỉ xem câu hỏi của chính mình
            btnXemTatCaCH.Visible = laAdmin;
            btnXemTatCaCH.Enabled = laAdmin;

            // Tab 5: Chỉ Admin được duyệt đăng tải đề thi cho SV và xem chi tiết đề thi
            btnDangTaiDe.Enabled = laAdmin;
            btnXemChiTietDe.Enabled = laAdmin;

            if (!laAdmin)
            {
                if (tabControl1.TabPages.ContainsKey("tabPageKhoaLop"))
                {
                    tabControl1.TabPages.RemoveByKey("tabPageKhoaLop");
                }

                btnThemKT.Enabled = false;
                btnCapNhatKT.Enabled = false;
                btnXoaKT.Enabled = false;

                btnThemMT.Enabled = false;
                btnCapNhatMT.Enabled = false;
                btnXoaMT.Enabled = false;
            }

            btnThemMon.Enabled = laAdmin;
            btnCapNhatMon.Enabled = laAdmin;
            btnXoaMon.Enabled = laAdmin;
        }

        // ================= TAB 1: MÔN HỌC =================
        private void KhoiTaoTabMonHoc()
        {
            LoadDanhSachMonLenLuoi();
        }

        private void HienThiDanhSachMon(List<MonDTO> dsMon)
        {
            dangTaiDanhSachMon = true;
            try
            {
                lsvMonHoc.Items.Clear();

                foreach (MonDTO mon in dsMon)
                {
                    ListViewItem item = new ListViewItem(mon.MaMon);
                    item.SubItems.Add(mon.TenMon);
                    item.SubItems.Add(mon.TinChi.ToString());
                    item.Tag = mon;
                    lsvMonHoc.Items.Add(item);
                }
            }
            finally
            {
                dangTaiDanhSachMon = false;
            }
        }

        private void LoadDanhSachMonLenLuoi()
        {
            HienThiDanhSachMon(monbus.DocDSMon());
            LamMoiFormMon();
        }

        private void XoaTrangPhanNhapMon()
        {
            maMonDangChon = "";
            maKhoaDangChon = "";

            txtMaMon.ReadOnly = false;
            txtMaMon.Clear();
            txtTenMon.Clear();

            numTinChi.Value = 3;
            lsvMonHoc.SelectedItems.Clear();
        }

        private void LamMoiFormMon()
        {
            XoaTrangPhanNhapMon();
            txtMaMon.Focus();
        }

        private int LaySoTinChi() => (int)numTinChi.Value;

        private bool KiemTraHopLeInputMonHoc()
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaMon.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return false;
            }

            return true;
        }

        private void lsvMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDanhSachMon || lsvMonHoc.SelectedItems.Count == 0) return;

            if (lsvMonHoc.SelectedItems[0].Tag is MonDTO mon)
            {
                maMonDangChon = mon.MaMon;
                maKhoaDangChon = mon.MaKhoa;

                txtMaMon.Text = mon.MaMon;
                txtMaMon.ReadOnly = true;
                txtTenMon.Text = mon.TenMon;
                numTinChi.Value = Math.Clamp(mon.TinChi, 1, 15);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLeInputMonHoc()) return;

            MonDTO mon = new MonDTO
            {
                MaMon = txtMaMon.Text,
                TenMon = txtTenMon.Text,
                TinChi = LaySoTinChi(),
                MaKhoa = ""
            };

            if (monbus.ThemMon(mon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonLenLuoi();
                NapDanhSachMonVaoCacCombo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maMonDangChon))
            {
                MessageBox.Show("Vui lòng chọn môn học trong danh sách trước khi cập nhật!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraHopLeInputMonHoc()) return;

            MonDTO mon = new MonDTO
            {
                MaMon = maMonDangChon,
                TenMon = txtTenMon.Text,
                TinChi = LaySoTinChi(),
                MaKhoa = maKhoaDangChon
            };

            if (monbus.CapNhatMon(mon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonLenLuoi();
                NapDanhSachMonVaoCacCombo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maMonDangChon))
            {
                MessageBox.Show("Vui lòng chọn môn học trong danh sách trước khi xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult traLoi = MessageBox.Show($"Bạn có chắc muốn xóa môn '{maMonDangChon}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;

            if (monbus.XoaMon(maMonDangChon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonLenLuoi();
                NapDanhSachMonVaoCacCombo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiMon_Click(object sender, EventArgs e)
        {
            txtTimKiemMon.Clear();
            LoadDanhSachMonLenLuoi();
        }

        private void btnTimMon_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiemMon.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDanhSachMonLenLuoi();
                return;
            }

            List<MonDTO> ketQua = monbus.TimKiemMon(tuKhoa);
            HienThiDanhSachMon(ketQua);
            XoaTrangPhanNhapMon();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy môn học nào phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ================= TAB 2: MA TRẬN ĐỀ THI =================
        private void KhoiTaoTabMaTran()
        {
            if (lsvMaTran.Columns.Count == 0)
            {
                lsvMaTran.Columns.Add("Mã ma trận", 100);
                lsvMaTran.Columns.Add("% Cơ bản", 80);
                lsvMaTran.Columns.Add("% Vận dụng", 90);
                lsvMaTran.Columns.Add("% VĐ Nâng cao", 105);
            }

            LamMoiFormMaTran();
            LoadDanhSachMaTran();
        }

        private void CapNhatTongTyLeMaTran(object? sender, EventArgs e)
        {
            double tong = DocSoThuc(txtTyLeCoBan.Text) + DocSoThuc(txtTyLeVanDung.Text) + DocSoThuc(txtTyLeNangCao.Text);
            txtTongTyLe.Text = tong.ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }

        private static double DocSoThuc(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            string chuan = raw.Trim().Replace(',', '.');
            return double.TryParse(chuan, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) ? val : 0;
        }

        private void LamMoiFormMaTran()
        {
            maMTDangChon = "";
            txtMaMT.ReadOnly = false;
            txtMaMT.Clear();
            txtTyLeCoBan.Text = "50";
            txtTyLeVanDung.Text = "30";
            txtTyLeNangCao.Text = "20";
            CapNhatTongTyLeMaTran(null, EventArgs.Empty);
            lsvMaTran.SelectedItems.Clear();
        }

        private void LoadDanhSachMaTran()
        {
            dangTaiMaTran = true;
            try
            {
                lsvMaTran.Items.Clear();
                DataTable dt = examConfigBUS.LayDanhSachMaTran();
                foreach (DataRow row in dt.Rows)
                {
                    string maMT = row["Ma_MT"]?.ToString()?.Trim() ?? "";
                    string cb = row["Ty_le_co_ban"]?.ToString() ?? "0";
                    string vd = row["Ty_le_van_dung"]?.ToString() ?? "0";
                    string vdnc = row["Ty_le_vd_nang_cao"]?.ToString() ?? "0";

                    ListViewItem item = new ListViewItem(maMT);
                    item.SubItems.Add(cb);
                    item.SubItems.Add(vd);
                    item.SubItems.Add(vdnc);
                    item.Tag = row;
                    lsvMaTran.Items.Add(item);
                }
            }
            finally
            {
                dangTaiMaTran = false;
            }
        }

        private void lsvMaTran_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiMaTran || lsvMaTran.SelectedItems.Count == 0) return;

            if (lsvMaTran.SelectedItems[0].Tag is DataRow row)
            {
                maMTDangChon = row["Ma_MT"]?.ToString()?.Trim() ?? "";
                txtMaMT.Text = maMTDangChon;
                txtMaMT.ReadOnly = true;

                txtTyLeCoBan.Text = row["Ty_le_co_ban"]?.ToString() ?? "0";
                txtTyLeVanDung.Text = row["Ty_le_van_dung"]?.ToString() ?? "0";
                txtTyLeNangCao.Text = row["Ty_le_vd_nang_cao"]?.ToString() ?? "0";
                CapNhatTongTyLeMaTran(null, EventArgs.Empty);
            }
        }

        private void LuuMaTranTuForm()
        {
            string maMT = txtMaMT.Text.Trim();
            double cb = DocSoThuc(txtTyLeCoBan.Text);
            double vd = DocSoThuc(txtTyLeVanDung.Text);
            double vdnc = DocSoThuc(txtTyLeNangCao.Text);

            
            if (!LaAdmin())
            {
                MessageBox.Show("Chỉ Admin mới có quyền thêm, cập nhật hoặc xóa ma trận đề thi!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = examConfigBUS.LuuMaTran(maMT, "", cb, vd, vdnc);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachMaTran();
            NapDanhSachMaTranVaoCombo();
            LamMoiFormMaTran();
        }

        private void btnThemMT_Click(object? sender, EventArgs e) => LuuMaTranTuForm();
        private void btnCapNhatMT_Click(object? sender, EventArgs e) => LuuMaTranTuForm();
        private void btnLamMoiMT_Click(object? sender, EventArgs e)
        {
            LamMoiFormMaTran();
            txtMaMT.Focus();
        }

        private void btnXoaMT_Click(object? sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Chỉ Admin mới có quyền thêm, cập nhật hoặc xóa ma trận đề thi!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(maMTDangChon))
            {
                MessageBox.Show("Vui lòng chọn ma trận cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa ma trận '{maMTDangChon}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (examConfigBUS.XoaMaTran(maMTDangChon))
            {
                MessageBox.Show("Đã xóa ma trận đề thi.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMaTran();
                NapDanhSachMaTranVaoCombo();
                LamMoiFormMaTran();
            }
            else
            {
                MessageBox.Show("Không thể xóa ma trận (có thể đang được đề thi sử dụng).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= TAB 3: NGÂN HÀNG CÂU HỎI =================
        private void KhoiTaoTabCauHoi()
        {
            KhoiTaoCotCauHoi();
            NapDanhSachMonVaoCombo(cmbMonCH, themMucGoiY: true);
            NapDapAnDungVaoCombo();

            bool laAdmin = VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            if (laAdmin)
                LoadTatCaCauHoi();
            else
                LoadCauHoiCaNhan();
        }

        private void KhoiTaoCotCauHoi()
        {
            if (lsvCauHoi.Columns.Count > 0) return;

            lsvCauHoi.Columns.Add("Mã Câu hỏi", 80);
            lsvCauHoi.Columns.Add("Môn", 120);
            lsvCauHoi.Columns.Add("Nội dung", 260);
            lsvCauHoi.Columns.Add("Nội Dung A", 180);
            lsvCauHoi.Columns.Add("Nội Dung B", 180);
            lsvCauHoi.Columns.Add("Nội Dung C", 180);
            lsvCauHoi.Columns.Add("Nội Dung D", 180);
            lsvCauHoi.Columns.Add("Đáp án đúng", 65);
            lsvCauHoi.Columns.Add("Độ khó", 90);
        }

        private void NapDanhSachMonVaoCombo(ComboBox cmb, bool themMucGoiY)
        {
            try
            {
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.DataSource = null;
                cmb.DisplayMember = "TenMon";
                cmb.ValueMember = "MaMon";

                List<MonDTO> dsMon = monbus.DocDSMon() ?? new List<MonDTO>();
                if (themMucGoiY)
                    dsMon.Insert(0, new MonDTO { MaMon = "", TenMon = "Chọn môn" });

                cmb.DataSource = dsMon;
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            }
            catch (Exception)
            {
                // Bỏ qua nếu mất kết nối
            }
        }

        private void NapDanhSachMonVaoCacCombo()
        {
            NapDanhSachMonVaoCombo(cmbMonCH, themMucGoiY: true);

            NapDanhSachMonVaoCombo(cmbMonDeThi, themMucGoiY: true);
        }

        private void NapDapAnDungVaoCombo()
        {
            cmbDapAnDung.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDapAnDung.Items.Clear();
            cmbDapAnDung.Items.Add("Chọn đáp án đúng");
            cmbDapAnDung.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cmbDapAnDung.SelectedIndex = 0;
        }

        private void LoadDanhSachCauHoiLenLuoi(List<CauHoiDTO> dsCauHoi)
        {
            dangTaiDanhSachCauHoi = true;
            try
            {
                lsvCauHoi.Items.Clear();

                foreach (CauHoiDTO ch in dsCauHoi)
                {
                    ListViewItem item = new ListViewItem(ch.MaCH);
                    item.SubItems.Add(ch.TenMon);
                    item.SubItems.Add(ch.NoiDung);
                    item.SubItems.Add(ch.DapAnA);
                    item.SubItems.Add(ch.DapAnB);
                    item.SubItems.Add(ch.DapAnC);
                    item.SubItems.Add(ch.DapAnD);
                    item.SubItems.Add(ch.DapAnDung);
                    item.SubItems.Add(ch.MucDo);
                    item.Tag = ch;
                    lsvCauHoi.Items.Add(item);
                }
            }
            finally
            {
                dangTaiDanhSachCauHoi = false;
            }
        }

        private void LoadTatCaCauHoi()
        {
            dangXemCaNhanCH = false;
            LoadDanhSachCauHoiLenLuoi(cauhoibus.DocDSCauHoi());
            LamMoiFormCauHoi();
        }

        private void LoadCauHoiCaNhan()
        {
            dangXemCaNhanCH = true;
            LoadDanhSachCauHoiLenLuoi(cauhoibus.LocTheoGiaoVien(LayMaGVDangNhap()));
            LamMoiFormCauHoi();
        }

        private void LamMoiFormCauHoi()
        {
            maCHDangChon = "";

            txtMaCH.ReadOnly = false;
            txtMaCH.Clear();
            txtNoiDungCH.Clear();
            txtDapAnA.Clear();
            txtDapAnB.Clear();
            txtDapAnC.Clear();
            txtDapAnD.Clear();

            if (cmbMonCH.Items.Count > 0) cmbMonCH.SelectedIndex = 0;
            if (cmbDapAnDung.Items.Count > 0) cmbDapAnDung.SelectedIndex = 0;

            rdoCoBan.Checked = true;
            rdoVanDung.Checked = false;
            rdoNangCao.Checked = false;

            lsvCauHoi.SelectedItems.Clear();
            txtMaCH.Focus();
        }

        private string LayMaGVDangNhap()
        {
            return VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? CauHoiBUS.MaGVAdmin
                : MaNguoiDungDangNhap;
        }

        private string LayMucDoDangChon()
        {
            if (rdoCoBan.Checked) return MucDoCoBan;
            if (rdoVanDung.Checked) return MucDoVanDung;
            if (rdoNangCao.Checked) return MucDoNangCao;
            return "";
        }

        private void ChonMucDo(string mucDo)
        {
            rdoCoBan.Checked = mucDo == MucDoCoBan;
            rdoVanDung.Checked = mucDo == MucDoVanDung;
            rdoNangCao.Checked = mucDo == MucDoNangCao;
        }

        private CauHoiDTO TaoCauHoiTuForm(string maCH)
        {
            return new CauHoiDTO
            {
                MaCH = (maCH ?? "").Trim(),
                MaMon = cmbMonCH.SelectedValue?.ToString() ?? "",
                MaGV = LayMaGVDangNhap(),
                NoiDung = txtNoiDungCH.Text,
                DapAnA = txtDapAnA.Text,
                DapAnB = txtDapAnB.Text,
                DapAnC = txtDapAnC.Text,
                DapAnD = txtDapAnD.Text,
                DapAnDung = cmbDapAnDung.SelectedItem?.ToString() ?? "",
                MucDo = LayMucDoDangChon()
            };
        }

        private void lsvCauHoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDanhSachCauHoi || lsvCauHoi.SelectedItems.Count == 0) return;

            if (lsvCauHoi.SelectedItems[0].Tag is CauHoiDTO ch)
            {
                maCHDangChon = ch.MaCH;

                txtMaCH.Text = ch.MaCH;
                txtMaCH.ReadOnly = true;

                if (!string.IsNullOrEmpty(ch.MaMon)) cmbMonCH.SelectedValue = ch.MaMon;

                txtNoiDungCH.Text = ch.NoiDung;
                txtDapAnA.Text = ch.DapAnA;
                txtDapAnB.Text = ch.DapAnB;
                txtDapAnC.Text = ch.DapAnC;
                txtDapAnD.Text = ch.DapAnD;

                if (!string.IsNullOrEmpty(ch.DapAnDung)) cmbDapAnDung.SelectedItem = ch.DapAnDung;
                ChonMucDo(ch.MucDo);
            }
        }

        private void TaiLaiDanhSachCauHoiTheoCheDo()
        {
            if (dangXemCaNhanCH)
                LoadDanhSachCauHoiLenLuoi(cauhoibus.LocTheoGiaoVien(LayMaGVDangNhap()));
            else
                LoadDanhSachCauHoiLenLuoi(cauhoibus.DocDSCauHoi());

            LamMoiFormCauHoi();
        }

        private void btnThemCH_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuControlCauHoi()) return;

            CauHoiDTO ch = TaoCauHoiTuForm(txtMaCH.Text);

            if (cauhoibus.ThemCauHoi(ch, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiLaiDanhSachCauHoiTheoCheDo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatCH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maCHDangChon))
            {
                MessageBox.Show("Vui lòng chọn câu hỏi trong danh sách trước khi cập nhật!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CauHoiDTO ch = TaoCauHoiTuForm(maCHDangChon);

            if (cauhoibus.CapNhatCauHoi(ch, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiLaiDanhSachCauHoiTheoCheDo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaCH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maCHDangChon))
            {
                MessageBox.Show("Vui lòng chọn câu hỏi trong danh sách trước khi xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult traLoi = MessageBox.Show($"Bạn có chắc muốn xóa câu hỏi '{maCHDangChon}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;

            if (cauhoibus.XoaCauHoi(maCHDangChon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiLaiDanhSachCauHoiTheoCheDo();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemTatCaCH_Click(object sender, EventArgs e)
        {
            if (!VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Giáo viên chỉ được xem danh sách câu hỏi do mình biên soạn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadTatCaCauHoi();
        }

        private void btnXemCaNhanCH_Click(object sender, EventArgs e)
        {
            LoadCauHoiCaNhan();
        }

        private void btnTimCH_Click(object? sender, EventArgs e)
        {
            if (CauHoiBUS.arrCauHoi.Count == 0)
            {
                if (dangXemCaNhanCH) cauhoibus.LocTheoGiaoVien(LayMaGVDangNhap());
                else cauhoibus.DocDSCauHoi();
            }

            string tuKhoa = txtTimKiemCH.Text.Trim();
            List<CauHoiDTO> kq = cauhoibus.TimKiemCauHoi(tuKhoa);
            LoadDanhSachCauHoiLenLuoi(kq);

            if (tuKhoa.Length > 0 && kq.Count == 0)
                MessageBox.Show("Không tìm thấy câu hỏi nào phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLamMoiCH_Click(object? sender, EventArgs e)
        {
            txtTimKiemCH.Clear();
            if (dangXemCaNhanCH) LoadDanhSachCauHoiLenLuoi(cauhoibus.LocTheoGiaoVien(LayMaGVDangNhap()));
            else LoadDanhSachCauHoiLenLuoi(cauhoibus.DocDSCauHoi());
            LamMoiFormCauHoi();
        }

        private void btnNhapExcelCH_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Chọn file Excel danh sách câu hỏi",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string maMonMacDinh = cmbMonCH.SelectedValue?.ToString() ?? "";

            if (!cauhoibus.NhapTuExcel(ofd.FileName, LayMaGVDangNhap(), maMonMacDinh,
                                       out List<KetQuaImportDTO> ketQua, out string thongBao))
            {
                MessageBox.Show(thongBao, "Lỗi nhập dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(TaoBaoCaoImport(ketQua, thongBao), "Kết quả nhập",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiLaiDanhSachCauHoiTheoCheDo();
        }

        private static string TaoBaoCaoImport(List<KetQuaImportDTO> ketQua, string tomTat)
        {
            List<KetQuaImportDTO> dsLoi = ketQua.Where(k => !k.ThanhCong).ToList();
            if (dsLoi.Count == 0) return tomTat;

            StringBuilder sb = new StringBuilder(tomTat);
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("Các dòng bị bỏ qua:");

            foreach (KetQuaImportDTO loi in dsLoi.Take(15))
            {
                sb.AppendLine($"- Dòng {loi.Dong}" +
                              (string.IsNullOrWhiteSpace(loi.MaCH) ? "" : $" ({loi.MaCH})") +
                              $": {loi.ThongBao}");
            }

            if (dsLoi.Count > 15)
            {
                sb.AppendLine($"... và {dsLoi.Count - 15} dòng lỗi khác");
            }

            return sb.ToString().TrimEnd();
        }

        private void SapXepNutChucNangTabCauHoi()
        {
            if (tabPage3 == null || btnNhapExcelCH == null || btnXemCaNhanCH == null || btnXemTatCaCH == null)
                return;

            int y = 282;
            int gap = 10;
            int rightEdge = Math.Max(600, tabPage3.ClientSize.Width - 16);

            btnNhapExcelCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnXemCaNhanCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnXemTatCaCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnNhapExcelCH.Width = 115;
            btnNhapExcelCH.Location = new System.Drawing.Point(rightEdge - btnNhapExcelCH.Width, y);

            btnXemCaNhanCH.Width = 120;
            btnXemCaNhanCH.Location = new System.Drawing.Point(btnNhapExcelCH.Left - gap - btnXemCaNhanCH.Width, y);

            btnXemTatCaCH.Width = 105;
            btnXemTatCaCH.Location = new System.Drawing.Point(btnXemCaNhanCH.Left - gap - btnXemTatCaCH.Width, y);
        }

        private void TabPage3_SizeChanged_NutChucNang(object? sender, EventArgs e)
        {
            int y = 282;
            int gap = 10;
            int rightEdge = Math.Max(620, tabPage3.ClientSize.Width - 16);

            btnNhapExcelCH.Location = new System.Drawing.Point(rightEdge - btnNhapExcelCH.Width, y);
            btnXemCaNhanCH.Location = new System.Drawing.Point(btnNhapExcelCH.Left - gap - btnXemCaNhanCH.Width, y);
            btnXemTatCaCH.Location = new System.Drawing.Point(btnXemCaNhanCH.Left - gap - btnXemTatCaCH.Width, y);
        }
        private bool KiemTraDuControlCauHoi()
        {
            if (string.IsNullOrWhiteSpace(txtMaCH.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã câu hỏi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaCH.Focus();
                return false;
            }

            string maMon = cmbMonCH.SelectedValue?.ToString()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(maMon))
            {
                MessageBox.Show("Vui lòng chọn Môn học!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMonCH.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNoiDungCH.Text))
            {
                MessageBox.Show("Vui lòng nhập Nội dung câu hỏi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoiDungCH.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDapAnA.Text))
            {
                MessageBox.Show("Vui lòng nhập Đáp án A!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDapAnA.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDapAnB.Text))
            {
                MessageBox.Show("Vui lòng nhập Đáp án B!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDapAnB.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDapAnC.Text))
            {
                MessageBox.Show("Vui lòng nhập Đáp án C!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDapAnC.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDapAnD.Text))
            {
                MessageBox.Show("Vui lòng nhập Đáp án D!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDapAnD.Focus();
                return false;
            }

            string dapAnDung = cmbDapAnDung.SelectedItem?.ToString()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(dapAnDung) || cmbDapAnDung.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn Đáp án đúng (A, B, C hoặc D)!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDapAnDung.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(LayMucDoDangChon()))
            {
                MessageBox.Show("Vui lòng chọn Mức độ câu hỏi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rdoCoBan.Focus();
                return false;
            }

            return true;
        }
        // ================= TAB 4: QUẢN LÝ KỲ THI =================
        private void KhoiTaoTabKyThi()
        {
            if (lsvKyThi.Columns.Count == 0)
            {
                lsvKyThi.Columns.Add("Mã kỳ thi", 95);
                lsvKyThi.Columns.Add("Tên kỳ thi", 130);
                lsvKyThi.Columns.Add("Năm học", 110);
                lsvKyThi.Columns.Add("Ngày bắt đầu", 110);
                lsvKyThi.Columns.Add("Ngày kết thúc", 110);
            }

            if (cmbTenKT.Items.Count == 0)
                cmbTenKT.Items.AddRange(new object[] { "Học kỳ 1", "Học kỳ 2", "Học kỳ 3" });

            dtpNgayThi.ValueChanged -= DtpNgayThi_ValueChanged;
            dtpNgayThi.ValueChanged += DtpNgayThi_ValueChanged;

            LamMoiFormKyThi();
            LoadDanhSachKyThi();
        }

        private void DtpNgayThi_ValueChanged(object? sender, EventArgs e)
        {
            if (dangTaiKyThi || dangSuaKyThi) return;
            if (dtpNgayKetThuc.Value.Date < dtpNgayThi.Value.Date)
                dtpNgayKetThuc.Value = dtpNgayThi.Value.Date;
        }

        private void LamMoiFormKyThi()
        {
            maKTDangChon = "";
            dangSuaKyThi = false;
            txtMaKT.ReadOnly = false;
            txtMaKT.Clear();
            if (cmbTenKT.Items.Count > 0) cmbTenKT.SelectedIndex = 0;
            txtNamHocKT.Text = $"{DateTime.Now.Year}-{DateTime.Now.Year + 1}";
            dtpNgayThi.Value = DateTime.Now.Date;
            dtpNgayKetThuc.Value = DateTime.Now.Date.AddDays(7);
            lsvKyThi.SelectedItems.Clear();
        }

        private void LoadDanhSachKyThi()
        {
            dangTaiKyThi = true;
            try
            {
                lsvKyThi.Items.Clear();
                DataTable dt = examConfigBUS.LayDanhSachKyThi();
                foreach (DataRow row in dt.Rows)
                {
                    string maKT = row["Ma_KT"]?.ToString()?.Trim() ?? "";
                    string tenKT = row["Ten_KT"]?.ToString()?.Trim() ?? "";
                    string namHoc = dt.Columns.Contains("Nam_Hoc") && row["Nam_Hoc"] != DBNull.Value
                        ? row["Nam_Hoc"]?.ToString()?.Trim() ?? ""
                        : "";
                    string ngayThi = row["Ngay_Thi"] != DBNull.Value
                        ? Convert.ToDateTime(row["Ngay_Thi"]).ToString("dd/MM/yyyy")
                        : "";
                    string ngayKT = dt.Columns.Contains("Ngay_Ket_Thuc") && row["Ngay_Ket_Thuc"] != DBNull.Value
                        ? Convert.ToDateTime(row["Ngay_Ket_Thuc"]).ToString("dd/MM/yyyy")
                        : ngayThi;

                    ListViewItem item = new ListViewItem(maKT);
                    item.SubItems.Add(tenKT);
                    item.SubItems.Add(namHoc);
                    item.SubItems.Add(ngayThi);
                    item.SubItems.Add(ngayKT);
                    item.Tag = row;
                    lsvKyThi.Items.Add(item);
                }
            }
            finally
            {
                dangTaiKyThi = false;
            }
        }

        private void lsvKyThi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiKyThi || lsvKyThi.SelectedItems.Count == 0) return;

            if (lsvKyThi.SelectedItems[0].Tag is DataRow row)
            {
                maKTDangChon = row["Ma_KT"]?.ToString()?.Trim() ?? "";
                dangSuaKyThi = true;
                txtMaKT.Text = maKTDangChon;
                txtMaKT.ReadOnly = true;

                string tenKT = row["Ten_KT"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(tenKT))
                    cmbTenKT.Text = tenKT;

                if (row.Table.Columns.Contains("Nam_Hoc") && row["Nam_Hoc"] != DBNull.Value)
                    txtNamHocKT.Text = row["Nam_Hoc"]?.ToString()?.Trim() ?? "";

                DateTime ngayBD = row["Ngay_Thi"] != DBNull.Value
                    ? Convert.ToDateTime(row["Ngay_Thi"]).Date
                    : DateTime.Today;
                dtpNgayThi.Value = ngayBD;

                DateTime ngayKT = row.Table.Columns.Contains("Ngay_Ket_Thuc") && row["Ngay_Ket_Thuc"] != DBNull.Value
                    ? Convert.ToDateTime(row["Ngay_Ket_Thuc"]).Date
                    : ngayBD;
                dtpNgayKetThuc.Value = ngayKT < ngayBD ? ngayBD : ngayKT;
            }
        }

        private void btnThemKT_Click(object? sender, EventArgs e)
        {
            string maKT = txtMaKT.Text.Trim().ToUpperInvariant();
            string tenKT = cmbTenKT.Text.Trim();
            string namHoc = txtNamHocKT.Text.Trim();

            var res = examConfigBUS.LuuKyThi(
                maKT, tenKT, dtpNgayThi.Value.Date,
                isEdit: false, namHoc: namHoc, ngayKetThuc: dtpNgayKetThuc.Value.Date);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachKyThi();
            NapDanhSachKyThiVaoCombo();
            LoadDanhSachDeThi();
            LamMoiFormKyThi();
        }

        private void btnLamMoiKT_Click(object? sender, EventArgs e)
        {
            LamMoiFormKyThi();
            txtMaKT.Focus();
        }

        private void btnCapNhatKT_Click(object? sender, EventArgs e)
        {
            if (!dangSuaKyThi || string.IsNullOrWhiteSpace(maKTDangChon))
            {
                MessageBox.Show("Vui lòng chọn kỳ thi cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenKT = cmbTenKT.Text.Trim();
            string namHoc = txtNamHocKT.Text.Trim();

            var res = examConfigBUS.LuuKyThi(
                maKTDangChon, tenKT, dtpNgayThi.Value.Date,
                isEdit: true, namHoc: namHoc, ngayKetThuc: dtpNgayKetThuc.Value.Date);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachKyThi();
            NapDanhSachKyThiVaoCombo();
            LoadDanhSachDeThi();
            LamMoiFormKyThi();
        }

        private void btnXoaKT_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maKTDangChon))
            {
                MessageBox.Show("Vui lòng chọn kỳ thi cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa kỳ thi '{maKTDangChon}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = examConfigBUS.XoaKyThiAnToan(maKTDangChon);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachKyThi();
            NapDanhSachKyThiVaoCombo();
            LamMoiFormKyThi();
        }

        // ================= TAB 5: QUẢN LÝ ĐỀ THI =================

        private bool LaAdmin()
            => VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        private string LayTrangThaiDeDangChon()
        {
            if (!string.IsNullOrWhiteSpace(maDeDangChon))
            {
                string ttDb = examConfigBUS.LayTrangThaiDeThi(maDeDangChon);
                if (!string.IsNullOrWhiteSpace(ttDb))
                    return ttDb;
            }

            if (lsvDeThi.SelectedItems.Count > 0 && lsvDeThi.SelectedItems[0].SubItems.Count > 8)
                return lsvDeThi.SelectedItems[0].SubItems[8].Text.Trim();

            if (lsvDeThi.SelectedItems.Count > 0 && lsvDeThi.SelectedItems[0].Tag is DataRow row &&
                row.Table.Columns.Contains("Trang_Thai") && row["Trang_Thai"] != DBNull.Value)
                return row["Trang_Thai"].ToString()?.Trim() ?? "";

            return "";
        }

        private void CapNhatTrangThaiNutDeThi()
        {
            bool coChonDe = !string.IsNullOrWhiteSpace(maDeDangChon);
            bool daDuyet = ExamConfigBUS.LaTrangThaiDaDuyet(LayTrangThaiDeDangChon());
            bool duocPhepSuaXoa = coChonDe && !daDuyet;

            btnCapNhatDe.Enabled = duocPhepSuaXoa;
            btnXoaDe.Enabled = duocPhepSuaXoa;
            btnDangTaiDe.Enabled = LaAdmin() && duocPhepSuaXoa;
            btnXemChiTietDe.Enabled = LaAdmin() && coChonDe;
        }

        private void GanSuKienTuClearFormDeThi()
        {
            tabPage5.MouseDown -= TabPage5_MouseDownClearForm;
            tabPage5.MouseDown += TabPage5_MouseDownClearForm;

            lsvDeThi.MouseDown -= LsvDeThi_MouseDownClearForm;
            lsvDeThi.MouseDown += LsvDeThi_MouseDownClearForm;
        }

        private void TabPage5_MouseDownClearForm(object? sender, MouseEventArgs e)
        {
            Control? child = tabPage5.GetChildAtPoint(e.Location);
            if (child == null || child == lsvDeThi)
            {
                if (!string.IsNullOrWhiteSpace(maDeDangChon) || !string.IsNullOrWhiteSpace(txtMaDe.Text))
                    LamMoiFormDeThi();
            }
        }

        private void LsvDeThi_MouseDownClearForm(object? sender, MouseEventArgs e)
        {
            ListViewHitTestInfo hit = lsvDeThi.HitTest(e.Location);
            if (hit.Item == null && (!string.IsNullOrWhiteSpace(maDeDangChon) || !string.IsNullOrWhiteSpace(txtMaDe.Text)))
            {
                LamMoiFormDeThi();
            }
        }

        private void KhoiTaoTabDeThi()
        {
            if (lsvDeThi.Columns.Count == 0)
            {
                lsvDeThi.Columns.Add("Mã đề", 90);
                lsvDeThi.Columns.Add("Môn", 75);
                lsvDeThi.Columns.Add("Ma trận", 75);
                lsvDeThi.Columns.Add("Kỳ thi", 80);
                lsvDeThi.Columns.Add("Số câu", 60);
                lsvDeThi.Columns.Add("Thời gian", 70);
                lsvDeThi.Columns.Add("Ngày BĐ", 90);
                lsvDeThi.Columns.Add("Ngày KT", 90);
                lsvDeThi.Columns.Add("Trạng thái", 105);
            }

            lsvDeThi.DoubleClick -= lsvDeThi_DoubleClick;
            lsvDeThi.DoubleClick += lsvDeThi_DoubleClick;

            GanSuKienTuClearFormDeThi();

            NapDanhSachMonVaoCombo(cmbMonDeThi, themMucGoiY: true);
            NapDanhSachMaTranVaoCombo();
            NapDanhSachKyThiVaoCombo();
            LamMoiFormDeThi();
            LoadDanhSachDeThi();
            CapNhatTrangThaiNutDeThi();
        }

        private void lsvDeThi_DoubleClick(object? sender, EventArgs e)
        {
            if (!LaAdmin()) return;
            if (lsvDeThi.SelectedItems.Count == 0) return;

            string maDe = lsvDeThi.SelectedItems[0].Text.Trim();
            if (!string.IsNullOrWhiteSpace(maDe))
                MoFormChiTietDeThi(maDe);
        }

        private void btnXemChiTietDe_Click(object? sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Chỉ Admin mới có quyền xem chi tiết đề thi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(maDeDangChon))
            {
                MessageBox.Show("Vui lòng chọn đề thi cần xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormChiTietDeThi(maDeDangChon);
        }

        private void MoFormChiTietDeThi(string maDe)
        {
            DataTable dt = examConfigBUS.LayChiTietDeThi(maDe);

            using Form frmChiTiet = new Form
            {
                Text = $"Chi tiết Đề thi: {maDe} ({dt.Rows.Count} câu hỏi)",
                Size = new System.Drawing.Size(960, 520),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9.5F)
            };

            Label lblHeader = new Label
            {
                Text = $"  Danh sách câu hỏi của đề thi [{maDe}] — Tổng số câu: {dt.Rows.Count}",
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                BackColor = System.Drawing.Color.FromArgb(235, 243, 255),
                ForeColor = System.Drawing.Color.FromArgb(20, 60, 130),
                Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
            };

            ListView lvChiTiet = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lvChiTiet.Columns.Add("STT", 50);
            lvChiTiet.Columns.Add("Câu hỏi", 290);
            lvChiTiet.Columns.Add("Nội dung A", 125);
            lvChiTiet.Columns.Add("Nội dung B", 125);
            lvChiTiet.Columns.Add("Nội dung C", 125);
            lvChiTiet.Columns.Add("Nội dung D", 125);
            lvChiTiet.Columns.Add("Đáp án đúng", 100);

            int stt = 1;
            foreach (DataRow r in dt.Rows)
            {
                ListViewItem item = new ListViewItem((stt++).ToString());
                item.SubItems.Add(r["Noi_Dung"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_A"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_B"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_C"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_D"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_Dung"]?.ToString()?.Trim() ?? "");
                item.SubItems[6].Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                item.SubItems[6].ForeColor = System.Drawing.Color.DarkGreen;
                lvChiTiet.Items.Add(item);
            }

            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = System.Drawing.Color.WhiteSmoke
            };

            Button btnDong = new Button
            {
                Text = "Đóng",
                Size = new System.Drawing.Size(90, 30),
                Location = new System.Drawing.Point(842, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = System.Drawing.Color.DodgerBlue,
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (_, _) => frmChiTiet.Close();

            pnlBottom.Controls.Add(btnDong);
            frmChiTiet.Controls.Add(lvChiTiet);
            frmChiTiet.Controls.Add(pnlBottom);
            frmChiTiet.Controls.Add(lblHeader);

            frmChiTiet.ShowDialog(this);
        }

        private void NapDanhSachMaTranVaoCombo()
        {
            DataTable dtMT = examConfigBUS.LayDanhSachMaTran();
            cmbMaTranDeThi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaTranDeThi.DisplayMember = "Ma_MT";
            cmbMaTranDeThi.ValueMember = "Ma_MT";
            cmbMaTranDeThi.DataSource = dtMT;
        }

        private void NapDanhSachKyThiVaoCombo()
        {
            DataTable dtKT = examConfigBUS.LayDanhSachKyThi();
            cmbKyThiDeThi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKyThiDeThi.DisplayMember = "Ma_KT";
            cmbKyThiDeThi.ValueMember = "Ma_KT";
            cmbKyThiDeThi.DataSource = dtKT;
        }

        private void LamMoiFormDeThi()
        {
            maDeDangChon = "";
            txtMaDe.ReadOnly = false;
            txtMaDe.Clear();
            txtSoLuongCau.Text = "10";
            txtThoiGianLamBai.Text = Math.Max(15, baiThiBUS.LayThoiGianMacDinh()).ToString();
            txtMaGVDangTai.Text = LaAdmin() ? "ADMIN" : MaNguoiDungDangNhap;
            if (cmbMonDeThi.Items.Count > 0) cmbMonDeThi.SelectedIndex = 0;
            if (cmbMaTranDeThi.Items.Count > 0) cmbMaTranDeThi.SelectedIndex = 0;
            if (cmbKyThiDeThi.Items.Count > 0) cmbKyThiDeThi.SelectedIndex = 0;
            lsvDeThi.SelectedItems.Clear();
            HienThiChiTietDeThi("");
            CapNhatTrangThaiNutDeThi();
        }

        private void LoadDanhSachDeThi()
        {
            dangTaiDeThi = true;
            try
            {
                lsvDeThi.Items.Clear();
                DataTable dt = LaAdmin()
                    ? examConfigBUS.LayDanhSachDeThi()
                    : examConfigBUS.LayDanhSachDeThiTheoGV(MaNguoiDungDangNhap);

                foreach (DataRow row in dt.Rows)
                {
                    string maDe = row["Ma_De"]?.ToString()?.Trim() ?? "";
                    string maMon = row["Ma_Mon"]?.ToString()?.Trim() ?? "";
                    string maMT = dt.Columns.Contains("Ma_MT") && row["Ma_MT"] != DBNull.Value ? row["Ma_MT"]?.ToString()?.Trim() ?? "" : "";
                    string maKT = dt.Columns.Contains("Ma_KT") && row["Ma_KT"] != DBNull.Value ? row["Ma_KT"]?.ToString()?.Trim() ?? "" : "";
                    string soCau = dt.Columns.Contains("So_Cau_Hoi") && row["So_Cau_Hoi"] != DBNull.Value ? row["So_Cau_Hoi"]?.ToString() ?? "0" : "0";
                    string thoiGian = dt.Columns.Contains("Thoi_Gian") && row["Thoi_Gian"] != DBNull.Value ? row["Thoi_Gian"]?.ToString() ?? "0" : "0";

                    string colBD = dt.Columns.Contains("Ngay_Bat_Dau_Hien_Thi") ? "Ngay_Bat_Dau_Hien_Thi" : "Ngay_Bat_Dau";
                    string colKT = dt.Columns.Contains("Ngay_Ket_Thuc_Hien_Thi") ? "Ngay_Ket_Thuc_Hien_Thi" : "Ngay_Ket_Thuc";

                    string ngayBD = dt.Columns.Contains(colBD) && row[colBD] != DBNull.Value
                        ? Convert.ToDateTime(row[colBD]).ToString("dd/MM/yyyy")
                        : "";
                    string ngayKT = dt.Columns.Contains(colKT) && row[colKT] != DBNull.Value
                        ? Convert.ToDateTime(row[colKT]).ToString("dd/MM/yyyy")
                        : ngayBD;

                    string trangThai = dt.Columns.Contains("Trang_Thai") && row["Trang_Thai"] != DBNull.Value ? row["Trang_Thai"]?.ToString() ?? "" : "";

                    ListViewItem item = new ListViewItem(maDe);
                    item.SubItems.Add(maMon);
                    item.SubItems.Add(maMT);
                    item.SubItems.Add(maKT);
                    item.SubItems.Add(soCau);
                    item.SubItems.Add(thoiGian);
                    item.SubItems.Add(ngayBD);
                    item.SubItems.Add(ngayKT);
                    item.SubItems.Add(trangThai);
                    item.Tag = row;
                    lsvDeThi.Items.Add(item);
                }
            }
            finally
            {
                dangTaiDeThi = false;
            }
            CapNhatTrangThaiNutDeThi();
            DienCotLuyenTap();
        }

        private void lsvDeThi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiDeThi) return;

            if (lsvDeThi.SelectedItems.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(maDeDangChon))
                    LamMoiFormDeThi();
                else
                    CapNhatTrangThaiNutDeThi();
                return;
            }

            if (lsvDeThi.SelectedItems[0].Tag is DataRow row)
            {
                maDeDangChon = row["Ma_De"]?.ToString()?.Trim() ?? "";
                txtMaDe.Text = maDeDangChon;
                txtMaDe.ReadOnly = true;

                string maMon = row["Ma_Mon"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(maMon)) cmbMonDeThi.SelectedValue = maMon;

                string maMT = row.Table.Columns.Contains("Ma_MT") ? row["Ma_MT"]?.ToString()?.Trim() ?? "" : "";
                if (!string.IsNullOrEmpty(maMT)) cmbMaTranDeThi.SelectedValue = maMT;

                string maKT = row.Table.Columns.Contains("Ma_KT") ? row["Ma_KT"]?.ToString()?.Trim() ?? "" : "";
                if (!string.IsNullOrEmpty(maKT)) cmbKyThiDeThi.SelectedValue = maKT;

                if (row.Table.Columns.Contains("So_Cau_Hoi"))
                    txtSoLuongCau.Text = row["So_Cau_Hoi"]?.ToString() ?? "10";
                if (row.Table.Columns.Contains("Thoi_Gian"))
                    txtThoiGianLamBai.Text = row["Thoi_Gian"]?.ToString() ?? "45";
                if (row.Table.Columns.Contains("Ma_GV") && row["Ma_GV"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Ma_GV"]?.ToString()))
                    txtMaGVDangTai.Text = row["Ma_GV"]?.ToString()?.Trim() ?? "";

                HienThiChiTietDeThi(maDeDangChon);
            }

            CapNhatTrangThaiNutDeThi();
        }

        private void HienThiChiTietDeThi(string maDe)
        {
            if (lsvChiTietDeThi == null || lblTieuDeChiTietDe == null) return;

            lsvChiTietDeThi.Items.Clear();
            if (string.IsNullOrWhiteSpace(maDe))
            {
                lblTieuDeChiTietDe.Text = "  Chi tiết câu hỏi của đề thi: (Nhấn vào 1 đề ở danh sách trên để xem)";
                return;
            }

            DataTable dt = examConfigBUS.LayChiTietDeThi(maDe);
            lblTieuDeChiTietDe.Text = $"  Chi tiết đề thi [{maDe}] — {dt.Rows.Count} câu hỏi";

            int stt = 1;
            foreach (DataRow r in dt.Rows)
            {
                ListViewItem item = new ListViewItem((stt++).ToString());
                item.SubItems.Add(r["Noi_Dung"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_A"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_B"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_C"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_D"]?.ToString() ?? "");
                item.SubItems.Add(r["Dap_An_Dung"]?.ToString()?.Trim() ?? "");
                item.SubItems[6].Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                item.SubItems[6].ForeColor = System.Drawing.Color.DarkGreen;
                lsvChiTietDeThi.Items.Add(item);
            }
        }

        private (double cb, double vd, double vdnc) LayTyLeMaTranDangChon(string maMT)
        {
            DataTable dt = examConfigBUS.LayDanhSachMaTran();
            DataRow? r = dt.AsEnumerable().FirstOrDefault(x =>
                string.Equals(x["Ma_MT"]?.ToString()?.Trim(), maMT, StringComparison.OrdinalIgnoreCase));

            if (r == null) return (50, 30, 20);

            return (
                Convert.ToDouble(r["Ty_le_co_ban"] == DBNull.Value ? 50 : r["Ty_le_co_ban"]),
                Convert.ToDouble(r["Ty_le_van_dung"] == DBNull.Value ? 30 : r["Ty_le_van_dung"]),
                Convert.ToDouble(r["Ty_le_vd_nang_cao"] == DBNull.Value ? 20 : r["Ty_le_vd_nang_cao"])
            );
        }

        private void btnThemDe_Click(object? sender, EventArgs e)
        {
            string maDe = txtMaDe.Text.Trim().ToUpperInvariant();
            string maMon = cmbMonDeThi.SelectedValue?.ToString() ?? "";
            string maMT = cmbMaTranDeThi.SelectedValue?.ToString() ?? "";
            string maKT = cmbKyThiDeThi.SelectedValue?.ToString() ?? "";
            string maGV = txtMaGVDangTai.Text.Trim();

            if (string.IsNullOrWhiteSpace(maMon))
            {
                MessageBox.Show("Vui lòng chọn Môn học cho đề thi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuongCau.Text.Trim(), out int soLuongCH) ||
                !int.TryParse(txtThoiGianLamBai.Text.Trim(), out int thoiGian))
            {
                MessageBox.Show("Số lượng câu hỏi và thời gian làm bài phải là số nguyên hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (cb, vd, vdnc) = LayTyLeMaTranDangChon(maMT);
            var res = examConfigBUS.SinhVaLuuDeThi(maDe, maKT, maMT, maMon, maGV, soLuongCH, thoiGian, cb, vd, vdnc);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachDeThi();
            LamMoiFormDeThi();
        }

        private void btnCapNhatDe_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maDeDangChon))
            {
                MessageBox.Show("Vui lòng chọn đề thi cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ExamConfigBUS.LaTrangThaiDaDuyet(LayTrangThaiDeDangChon()))
            {
                MessageBox.Show("Đề thi đã được duyệt, không được phép cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTrangThaiNutDeThi();
                return;
            }

            if (!int.TryParse(txtSoLuongCau.Text.Trim(), out int soLuongCH) ||
                !int.TryParse(txtThoiGianLamBai.Text.Trim(), out int thoiGian))
            {
                MessageBox.Show("Số lượng câu hỏi và thời gian làm bài phải là số nguyên hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMon = cmbMonDeThi.SelectedValue?.ToString() ?? "";
            string maMT = cmbMaTranDeThi.SelectedValue?.ToString() ?? "";
            string maKT = cmbKyThiDeThi.SelectedValue?.ToString() ?? "";

            var res = examConfigBUS.CapNhatDeThi(maDeDangChon, maKT, maMT, maMon, soLuongCH, thoiGian);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTrangThaiNutDeThi();
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachDeThi();
            LamMoiFormDeThi();
        }

        private void btnXoaDe_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maDeDangChon))
            {
                MessageBox.Show("Vui lòng chọn đề thi cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ExamConfigBUS.LaTrangThaiDaDuyet(LayTrangThaiDeDangChon()))
            {
                MessageBox.Show("Đề thi đã được duyệt, không được phép xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTrangThaiNutDeThi();
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa đề thi '{maDeDangChon}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var res = examConfigBUS.XoaDeThiAnToan(maDeDangChon);
                if (!res.ok)
                {
                    MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CapNhatTrangThaiNutDeThi();
                    return;
                }

                MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachDeThi();
                LamMoiFormDeThi();
            }
            catch (Exception ex) when (ex.Message.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase)
                                    || ex.Message.Contains("FK_", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa đề này vì đã có sinh viên thực hiện",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa đề thi: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangTaiDe_Click(object? sender, EventArgs e)
        {
            var res = examConfigBUS.DuyetVaDangTaiDeThi(maDeDangChon, LaAdmin());
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTrangThaiNutDeThi();
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachDeThi();
            if (!string.IsNullOrWhiteSpace(maDeDangChon))
                HienThiChiTietDeThi(maDeDangChon);
        }

        // ================= TAB KHOA - LỚP (CHỈ ADMIN) =================
        private void KhoiTaoTabKhoaLop()
        {
            LoadDanhSachKhoa();
            LoadDanhSachLop();
        }

        private void LoadDanhSachKhoa()
        {
            dangTaiKhoaLop = true;
            try
            {
                lsvKhoa.Items.Clear();
                List<KhoaDTO> dsKhoa = adminBUS.DocDSKhoa() ?? new List<KhoaDTO>();
                foreach (var k in dsKhoa)
                {
                    ListViewItem item = new ListViewItem(k.MaKhoa);
                    item.SubItems.Add(k.TenKhoa);
                    item.Tag = k;
                    lsvKhoa.Items.Add(item);
                }

                cmbKhoaCuaLop.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbKhoaCuaLop.DataSource = null;
                cmbKhoaCuaLop.DisplayMember = "TenKhoa";
                cmbKhoaCuaLop.ValueMember = "MaKhoa";
                cmbKhoaCuaLop.DataSource = dsKhoa;
            }
            finally
            {
                dangTaiKhoaLop = false;
            }
        }

        private void LoadDanhSachLop()
        {
            dangTaiKhoaLop = true;
            try
            {
                lsvLop.Items.Clear();
                List<LopDTO> dsLop = adminBUS.DocDSLop() ?? new List<LopDTO>();
                foreach (var l in dsLop)
                {
                    ListViewItem item = new ListViewItem(l.MaLop);
                    item.SubItems.Add(l.MaKhoa);
                    item.Tag = l;
                    lsvLop.Items.Add(item);
                }
            }
            finally
            {
                dangTaiKhoaLop = false;
            }
        }

        private void lsvKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiKhoaLop || lsvKhoa.SelectedItems.Count == 0) return;
            if (lsvKhoa.SelectedItems[0].Tag is KhoaDTO k)
            {
                maKhoaQuanLyDangChon = k.MaKhoa;
                txtMaKhoa.Text = k.MaKhoa;
                txtMaKhoa.ReadOnly = true;
                txtTenKhoa.Text = k.TenKhoa;
            }
        }

        private void btnThemKhoa_Click(object? sender, EventArgs e)
        {
            var res = adminBUS.ThemKhoaAnToan(txtMaKhoa.Text, txtTenKhoa.Text);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormKhoa();
            LoadDanhSachKhoa();
        }

        private void btnCapNhatKhoa_Click(object? sender, EventArgs e)
        {
            var res = adminBUS.CapNhatKhoaAnToan(maKhoaQuanLyDangChon, txtTenKhoa.Text);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormKhoa();
            LoadDanhSachKhoa();
        }

        private void btnXoaKhoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maKhoaQuanLyDangChon))
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khoa '{maKhoaQuanLyDangChon}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = adminBUS.XoaKhoaAnToan(maKhoaQuanLyDangChon);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormKhoa();
            LoadDanhSachKhoa();
        }

        private void LamMoiFormKhoa()
        {
            maKhoaQuanLyDangChon = "";
            txtMaKhoa.ReadOnly = false;
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();
            lsvKhoa.SelectedItems.Clear();
            txtMaKhoa.Focus();
        }

        private void LamMoiFormLop()
        {
            maLopDangChon = "";
            txtMaLop.ReadOnly = false;
            txtMaLop.Clear();
            if (cmbKhoaCuaLop.Items.Count > 0) cmbKhoaCuaLop.SelectedIndex = 0;
            lsvLop.SelectedItems.Clear();
            txtMaLop.Focus();
        }

        private void btnLamMoiKhoa_Click(object? sender, EventArgs e) => LamMoiFormKhoa();
        private void btnLamMoiLop_Click(object? sender, EventArgs e) => LamMoiFormLop();

        private void lsvLop_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiKhoaLop || lsvLop.SelectedItems.Count == 0) return;
            if (lsvLop.SelectedItems[0].Tag is LopDTO l)
            {
                maLopDangChon = l.MaLop;
                txtMaLop.Text = l.MaLop;
                txtMaLop.ReadOnly = true;
                if (!string.IsNullOrWhiteSpace(l.MaKhoa))
                    cmbKhoaCuaLop.SelectedValue = l.MaKhoa;
            }
        }

        private void btnThemLop_Click(object? sender, EventArgs e)
        {
            string maKhoa = cmbKhoaCuaLop.SelectedValue?.ToString() ?? "";
            var res = adminBUS.ThemLopAnToan(txtMaLop.Text, maKhoa);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormLop();
            LoadDanhSachLop();
        }

        private void btnCapNhatLop_Click(object? sender, EventArgs e)
        {
            string maKhoa = cmbKhoaCuaLop.SelectedValue?.ToString() ?? "";
            var res = adminBUS.CapNhatLopAnToan(maLopDangChon, maKhoa);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormLop();
            LoadDanhSachLop();
        }

        private void btnXoaLop_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maLopDangChon))
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa lớp '{maLopDangChon}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = adminBUS.XoaLopAnToan(maLopDangChon);
            if (!res.ok)
            {
                MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(res.msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormLop();
            LoadDanhSachLop();
        }

        private void tabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            
            examConfigBUS.DongBoTrangThaiDeThi();

            if (tabControl1.SelectedTab == tabPage1)
            {
                LoadDanhSachMonLenLuoi();
            }
            else if (tabControl1.SelectedTab == tabPage3)
            {
                NapDanhSachMonVaoCombo(cmbMonCH, themMucGoiY: true);
                bool laAdmin = VaiTroDangNhap.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                if (!laAdmin || dangXemCaNhanCH)
                    LoadDanhSachCauHoiLenLuoi(cauhoibus.LocTheoGiaoVien(LayMaGVDangNhap()));
                else
                    LoadDanhSachCauHoiLenLuoi(cauhoibus.DocDSCauHoi());
            }
            else if (tabControl1.SelectedTab == tabPage4)
            {
                LoadDanhSachKyThi();
            }
            else if (tabControl1.SelectedTab == tabPage5)
            {
                NapDanhSachMonVaoCombo(cmbMonDeThi, themMucGoiY: true);
                NapDanhSachMaTranVaoCombo();
                NapDanhSachKyThiVaoCombo();
                LoadDanhSachDeThi();
            }
            else if (tabControl1.SelectedTab == tabPageKhoaLop)
            {
                KhoiTaoTabKhoaLop();
            }
        }

        private void FormGiaoVien_Load_1(object sender, EventArgs e) { }
        private void lsvMonHoc_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void txtTenMon_TextChanged(object sender, EventArgs e) { }
        private void btnCapNhatMon_Click_1(object sender, EventArgs e) { }
        private void grpThongTinMon_Enter(object sender, EventArgs e) { }
        private void txtTimKiemCH_TextChanged(object sender, EventArgs e) { }

        // ================= GIAO DIỆN ĐỒNG BỘ =================
        private void ApDungGiaoDienDongBo()
        {
            // 1. Đồng bộ Form & Font (1080x680, Segoe UI 9.5F)
            this.Size = new System.Drawing.Size(1080, 680);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            foreach (TabPage tp in tabControl1.TabPages)
            {
                tp.BackColor = System.Drawing.Color.White;
                tp.Padding = new Padding(12);
            }

            // 2. Hàm tiện ích định dạng Button: mọi nút có màu nền đều chữ trắng rõ nét
            void StyleButton(Button btn, System.Drawing.Color bg, System.Drawing.Color fg, bool bold = true)
            {
                if (btn == null) return;
                btn.BackColor = bg;
                btn.ForeColor = fg;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = bg == System.Drawing.Color.WhiteSmoke ? 1 : 0;
                btn.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
                btn.Font = new System.Drawing.Font("Segoe UI", 9F, bold ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
                btn.Height = 30;
                btn.Cursor = Cursors.Hand;
            }

            System.Drawing.Color colThem = System.Drawing.Color.DodgerBlue;       // Thêm / Tìm kiếm
            System.Drawing.Color colCapNhat = System.Drawing.Color.SeaGreen;      // Cập nhật
            System.Drawing.Color colXoa = System.Drawing.Color.Firebrick;         // Xóa
            System.Drawing.Color colExcel = System.Drawing.Color.ForestGreen;     // Nhập Excel
            System.Drawing.Color colDangTai = System.Drawing.Color.DarkSlateGray; // Đăng tải
            System.Drawing.Color colLocXem = System.Drawing.Color.SteelBlue;      // Lọc xem (chữ trắng)
            System.Drawing.Color colNeutral = System.Drawing.Color.WhiteSmoke;    // Làm mới (chữ tối trên nền trắng)
            System.Drawing.Color colTextDark = System.Drawing.Color.FromArgb(30, 41, 59);

            // Tab 1: Môn học
            StyleButton(btnThemMon, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatMon, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaMon, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiMon, colNeutral, colTextDark, false);
            StyleButton(btnTimMon, colThem, System.Drawing.Color.White);

            // Tab 2: Ma trận Đề thi
            StyleButton(btnThemMT, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatMT, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaMT, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiMT, colNeutral, colTextDark, false);
            txtTongTyLe.BackColor = System.Drawing.Color.AliceBlue;
            txtTongTyLe.ForeColor = System.Drawing.Color.DarkBlue;
            txtTongTyLe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            // Tab 3: Ngân hàng Câu hỏi
            StyleButton(btnThemCH, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatCH, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaCH, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiCH, colNeutral, colTextDark, false);
            StyleButton(btnTimCH, colThem, System.Drawing.Color.White);
            StyleButton(btnXemTatCaCH, colLocXem, System.Drawing.Color.White);
            StyleButton(btnXemCaNhanCH, colLocXem, System.Drawing.Color.White);
            StyleButton(btnNhapExcelCH, colExcel, System.Drawing.Color.White);

            // Tab 4: Quản lý Kỳ thi
            StyleButton(btnThemKT, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatKT, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaKT, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiKT, colNeutral, colTextDark, false);
            // Tab 5: Quản lý Đề thi
            StyleButton(btnThemDe, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatDe, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaDe, colXoa, System.Drawing.Color.White);
            StyleButton(btnDangTaiDe, colDangTai, System.Drawing.Color.White);
            StyleButton(btnXemChiTietDe, colLocXem, System.Drawing.Color.White);

            // Tab 6: Khoa - Lớp
            StyleButton(btnThemKhoa, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatKhoa, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaKhoa, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiKhoa, colNeutral, colTextDark, false);
            StyleButton(btnThemLop, colThem, System.Drawing.Color.White);
            StyleButton(btnCapNhatLop, colCapNhat, System.Drawing.Color.White);
            StyleButton(btnXoaLop, colXoa, System.Drawing.Color.White);
            StyleButton(btnLamMoiLop, colNeutral, colTextDark, false);

            // 3. Định dạng chung ListView
            void StyleListView(ListView lv)
            {
                if (lv == null) return;
                lv.BackColor = System.Drawing.Color.White;
                lv.Font = new System.Drawing.Font("Segoe UI", 9.5F);
                lv.FullRowSelect = true;
                lv.GridLines = true;
                lv.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (var lv in new[] { lsvMonHoc, lsvMaTran, lsvCauHoi, lsvKyThi, lsvDeThi, lsvKhoa, lsvLop })
                StyleListView(lv);

            // --- TAB 1: MÔN HỌC ---
            grpThongTinMon.Location = new System.Drawing.Point(14, 12);
            grpThongTinMon.Size = new System.Drawing.Size(1020, 76);
            grpThongTinMon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            label10.Location = new System.Drawing.Point(18, 32);
            txtMaMon.Location = new System.Drawing.Point(92, 28);
            txtMaMon.Width = 135;

            label11.Location = new System.Drawing.Point(248, 32);
            txtTenMon.Location = new System.Drawing.Point(328, 28);
            txtTenMon.Width = 270;

            label12.Location = new System.Drawing.Point(618, 32);
            numTinChi.Location = new System.Drawing.Point(678, 28);
            numTinChi.Width = 95;

            btnThemMon.Location = new System.Drawing.Point(14, 98);
            btnCapNhatMon.Location = new System.Drawing.Point(114, 98);
            btnXoaMon.Location = new System.Drawing.Point(214, 98);
            btnLamMoiMon.Location = new System.Drawing.Point(314, 98);
            txtTimKiemMon.Location = new System.Drawing.Point(610, 100);
            txtTimKiemMon.Width = 248;
            txtTimKiemMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimMon.Location = new System.Drawing.Point(866, 98);
            btnTimMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lsvMonHoc.Location = new System.Drawing.Point(14, 138);
            lsvMonHoc.Size = new System.Drawing.Size(1020, 470);
            lsvMonHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            if (lsvMonHoc.Columns.Count >= 3)
            {
                lsvMonHoc.Columns[0].Width = 180;
                lsvMonHoc.Columns[1].Width = 640;
                lsvMonHoc.Columns[2].Width = 180;
            }

            // --- TAB 2: MA TRẬN ĐỀ THI ---
            label13.Location = new System.Drawing.Point(18, 34);
            txtMaMT.Location = new System.Drawing.Point(218, 30);
            txtMaMT.Width = 115;

            label15.Location = new System.Drawing.Point(18, 72);
            txtTyLeCoBan.Location = new System.Drawing.Point(218, 68);
            txtTyLeCoBan.Width = 115;

            label16.Location = new System.Drawing.Point(18, 108);
            txtTyLeVanDung.Location = new System.Drawing.Point(218, 104);
            txtTyLeVanDung.Width = 115;

            label17.Location = new System.Drawing.Point(18, 144);
            txtTyLeNangCao.Location = new System.Drawing.Point(218, 140);
            txtTyLeNangCao.Width = 115;

            label33.Location = new System.Drawing.Point(18, 182);
            txtTongTyLe.Location = new System.Drawing.Point(218, 178);
            txtTongTyLe.Width = 115;

            lsvMaTran.Location = new System.Drawing.Point(350, 16);
            lsvMaTran.Size = new System.Drawing.Size(684, 545);
            lsvMaTran.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThemMT.Location = new System.Drawing.Point(350, 572);
            btnThemMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhatMT.Location = new System.Drawing.Point(436, 572);
            btnCapNhatMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaMT.Location = new System.Drawing.Point(522, 572);
            btnXoaMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoiMT.Location = new System.Drawing.Point(608, 572);
            btnLamMoiMT.Width = 85;
            btnLamMoiMT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // --- TAB 3: NGÂN HÀNG CÂU HỎI ---
            label1.Location = new System.Drawing.Point(17, 18);
            txtMaCH.Location = new System.Drawing.Point(129, 15);
            txtMaCH.Width = 110;

            label2.Location = new System.Drawing.Point(255, 18);
            cmbMonCH.Location = new System.Drawing.Point(298, 15);
            cmbMonCH.Width = 220;

            label3.Location = new System.Drawing.Point(17, 50);
            txtNoiDungCH.Location = new System.Drawing.Point(129, 46);
            txtNoiDungCH.Width = 905;
            txtNoiDungCH.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            label4.Location = new System.Drawing.Point(17, 88);
            txtDapAnA.Location = new System.Drawing.Point(44, 84);
            txtDapAnA.Width = 474;

            label5.Location = new System.Drawing.Point(534, 88);
            txtDapAnB.Location = new System.Drawing.Point(560, 84);
            txtDapAnB.Width = 474;
            txtDapAnB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            label6.Location = new System.Drawing.Point(17, 124);
            txtDapAnC.Location = new System.Drawing.Point(44, 120);
            txtDapAnC.Width = 474;

            label7.Location = new System.Drawing.Point(534, 124);
            txtDapAnD.Location = new System.Drawing.Point(560, 120);
            txtDapAnD.Width = 474;
            txtDapAnD.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            label8.Location = new System.Drawing.Point(17, 164);
            cmbDapAnDung.Location = new System.Drawing.Point(112, 160);
            cmbDapAnDung.Width = 155;

            label9.Location = new System.Drawing.Point(17, 200);
            rdoCoBan.Location = new System.Drawing.Point(90, 198);
            rdoVanDung.Location = new System.Drawing.Point(165, 198);
            rdoNangCao.Location = new System.Drawing.Point(250, 198);

            btnThemCH.Location = new System.Drawing.Point(17, 238);
            btnCapNhatCH.Location = new System.Drawing.Point(106, 238);
            btnXoaCH.Location = new System.Drawing.Point(204, 238);
            btnLamMoiCH.Location = new System.Drawing.Point(284, 238);

            txtTimKiemCH.Location = new System.Drawing.Point(17, 284);
            txtTimKiemCH.Width = 260;
            btnTimCH.Location = new System.Drawing.Point(285, 282);

            btnNhapExcelCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnXemCaNhanCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnXemTatCaCH.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnNhapExcelCH.Width = 115;
            btnXemCaNhanCH.Width = 122;
            btnXemTatCaCH.Width = 102;

            void CapNhatViTri3NutBenPhaiTab3()
            {
                int y = 282;
                int gap = 10;
                int rightEdge = Math.Max(620, tabPage3.ClientSize.Width - 16);

                btnNhapExcelCH.Location = new System.Drawing.Point(rightEdge - btnNhapExcelCH.Width, y);
                btnXemCaNhanCH.Location = new System.Drawing.Point(btnNhapExcelCH.Left - gap - btnXemCaNhanCH.Width, y);
                btnXemTatCaCH.Location = new System.Drawing.Point(btnXemCaNhanCH.Left - gap - btnXemTatCaCH.Width, y);
            }

            CapNhatViTri3NutBenPhaiTab3();
            tabPage3.SizeChanged -= TabPage3_SizeChanged_NutChucNang;
            tabPage3.SizeChanged += TabPage3_SizeChanged_NutChucNang;

            lsvCauHoi.Location = new System.Drawing.Point(17, 320);
            lsvCauHoi.Size = new System.Drawing.Size(1017, 290);
            lsvCauHoi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // --- TAB 4: QUẢN LÝ KỲ THI ---
            label18.Location = new System.Drawing.Point(18, 36);
            txtMaKT.Location = new System.Drawing.Point(108, 32);
            txtMaKT.Width = 115;

            label19.Location = new System.Drawing.Point(18, 74);
            cmbTenKT.Location = new System.Drawing.Point(108, 70);
            cmbTenKT.Width = 115;

            label28.Location = new System.Drawing.Point(18, 112);
            txtNamHocKT.Location = new System.Drawing.Point(108, 108);
            txtNamHocKT.Width = 115;

            label20.Location = new System.Drawing.Point(18, 150);
            dtpNgayThi.Location = new System.Drawing.Point(108, 146);
            dtpNgayThi.Width = 115;

            labelNgayKetThuc.Location = new System.Drawing.Point(18, 188);
            dtpNgayKetThuc.Location = new System.Drawing.Point(108, 184);
            dtpNgayKetThuc.Width = 115;

            lsvKyThi.Location = new System.Drawing.Point(242, 24);
            lsvKyThi.Size = new System.Drawing.Size(792, 535);
            lsvKyThi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThemKT.Location = new System.Drawing.Point(242, 570);
            btnThemKT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhatKT.Location = new System.Drawing.Point(328, 570);
            btnCapNhatKT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaKT.Location = new System.Drawing.Point(414, 570);
            btnXoaKT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoiKT.Location = new System.Drawing.Point(500, 570);
            btnLamMoiKT.Width = 85;
            btnLamMoiKT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // --- TAB 5: QUẢN LÝ ĐỀ THI ---
            int xLabelTab5 = 18;
            int xInputTab5 = 148;
            int wInputTab5 = 115;

            label21.Location = new System.Drawing.Point(xLabelTab5, 32);
            txtMaDe.Location = new System.Drawing.Point(xInputTab5, 29);
            txtMaDe.Width = wInputTab5;

            label22.Location = new System.Drawing.Point(xLabelTab5, 68);
            cmbMonDeThi.Location = new System.Drawing.Point(xInputTab5, 65);
            cmbMonDeThi.Width = wInputTab5;

            label23.Location = new System.Drawing.Point(xLabelTab5, 104);
            cmbMaTranDeThi.Location = new System.Drawing.Point(xInputTab5, 101);
            cmbMaTranDeThi.Width = wInputTab5;

            label24.Location = new System.Drawing.Point(xLabelTab5, 140);
            cmbKyThiDeThi.Location = new System.Drawing.Point(xInputTab5, 137);
            cmbKyThiDeThi.Width = wInputTab5;

            label25.Location = new System.Drawing.Point(xLabelTab5, 176);
            txtSoLuongCau.Location = new System.Drawing.Point(xInputTab5, 173);
            txtSoLuongCau.Width = wInputTab5;

            label27.Location = new System.Drawing.Point(xLabelTab5, 212);
            txtThoiGianLamBai.Location = new System.Drawing.Point(xInputTab5, 209);
            txtThoiGianLamBai.Width = wInputTab5;

            label26.Location = new System.Drawing.Point(xLabelTab5, 248);
            txtMaGVDangTai.Location = new System.Drawing.Point(xInputTab5, 245);
            txtMaGVDangTai.Width = wInputTab5;

            int chieuCaoNutTab5 = 30;
            int khoangCachDayTab5 = chieuCaoNutTab5 + 14;
            int heightTab5 = Math.Max(420, tabPage5.ClientSize.Height > 0 ? tabPage5.ClientSize.Height : 604);
            int yNutTab5 = heightTab5 - khoangCachDayTab5;

            lsvDeThi.Location = new System.Drawing.Point(282, 14);
            lsvDeThi.Size = new System.Drawing.Size(Math.Max(420, tabPage5.ClientSize.Width - 296), Math.Max(220, yNutTab5 - 24));
            lsvDeThi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnThemDe.Location = new System.Drawing.Point(282, yNutTab5);
            btnThemDe.Width = 80;
            btnThemDe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnCapNhatDe.Location = new System.Drawing.Point(368, yNutTab5);
            btnCapNhatDe.Width = 85;
            btnCapNhatDe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnXoaDe.Location = new System.Drawing.Point(459, yNutTab5);
            btnXoaDe.Width = 75;
            btnXoaDe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnDangTaiDe.Location = new System.Drawing.Point(540, yNutTab5);
            btnDangTaiDe.Width = 96;
            btnDangTaiDe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnXemChiTietDe.Location = new System.Drawing.Point(642, yNutTab5);
            btnXemChiTietDe.Width = 98;
            btnXemChiTietDe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // --- TAB 6: QUẢN LÝ KHOA - LỚP ---
            grpKhoa.Location = new System.Drawing.Point(14, 14);
            grpKhoa.Size = new System.Drawing.Size(495, 594);
            grpKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lsvKhoa.Size = new System.Drawing.Size(471, 425);
            lsvKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThemKhoa.Location = new System.Drawing.Point(14, 548);
            btnThemKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhatKhoa.Location = new System.Drawing.Point(100, 548);
            btnCapNhatKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaKhoa.Location = new System.Drawing.Point(186, 548);
            btnXoaKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoiKhoa.Location = new System.Drawing.Point(272, 548);
            btnLamMoiKhoa.Width = 85;
            btnLamMoiKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            grpLop.Location = new System.Drawing.Point(524, 14);
            grpLop.Size = new System.Drawing.Size(510, 594);
            grpLop.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lsvLop.Size = new System.Drawing.Size(486, 425);
            lsvLop.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThemLop.Location = new System.Drawing.Point(16, 548);
            btnThemLop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhatLop.Location = new System.Drawing.Point(102, 548);
            btnCapNhatLop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaLop.Location = new System.Drawing.Point(188, 548);
            btnXoaLop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoiLop.Location = new System.Drawing.Point(274, 548);
            btnLamMoiLop.Width = 85;
            btnLamMoiLop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        }

        private void btnXoaKhoa_Click_1(object sender, EventArgs e)
        {

        }

        // ======================================================================
        // Bổ sung cho FormGiaoVien:
        //  - Tab 5: nút Admin "Đăng tải lên phần luyện tập" + cột "Luyện tập".
        //  - Tab 6: "Tài liệu hướng dẫn" — GV đăng tải PDF/Video theo môn, năm học, học kỳ; Admin duyệt / từ chối.
        // ======================================================================

        private Button btnDangLuyenTap = null!;
        private const int CotLuyenTap = 9;

        private TabPage tabTaiLieu = null!;
        private TextBox txtTenTL = null!, txtNguonTL = null!;
        private ComboBox cmbMonTL = null!, cmbNamHocTL = null!, cmbHocKyTL = null!, cmbLoaiTL = null!, cmbLocTrangThaiTL = null!;
        private ListView lsvTaiLieu = null!;
        private Button btnDuyetTL = null!, btnTuChoiTL = null!;

        private void KhoiTaoChucNangHocTap()
        {
            KhoiTaoNutLuyenTap();
            KhoiTaoTabTaiLieu();

            // Nhãn "Môn:" thừa ở tab Ma trận (không có ô nhập đi kèm) — đang đè lên "Tỷ lệ % câu Cơ bản"
            label14.Visible = false;

            // Kích thước cố định trong ApDungGiaoDienDongBo() được tính cho form 1080px; khi tab page hẹp hơn
            // lúc khởi tạo, control neo phải bị tràn ra ngoài mép. Thu lại cho vừa mỗi khi kích thước đổi.
            Load += (s, e) => ThuGonControlTranMepPhai(tabControl1);
            tabControl1.SizeChanged += (s, e) => ThuGonControlTranMepPhai(tabControl1);
            tabControl1.SelectedIndexChanged += (s, e) => ThuGonControlTranMepPhai(tabControl1);
        }

        private const int LeMepPhai = 12;

        /// <summary>Control neo Trái+Phải mà vượt mép phải vùng chứa thì thu hẹp lại; đệ quy vào GroupBox/Panel.</summary>
        private static void ThuGonControlTranMepPhai(Control vungChua)
        {
            foreach (Control c in vungChua.Controls)
            {
                if (c is TabPage || c.Dock != DockStyle.None)
                {
                    ThuGonControlTranMepPhai(c);
                    continue;
                }

                bool neoTraiPhai = (c.Anchor & AnchorStyles.Left) != 0 && (c.Anchor & AnchorStyles.Right) != 0;
                int mepPhai = vungChua.ClientSize.Width - LeMepPhai;
                if (neoTraiPhai && vungChua.ClientSize.Width > 0 && c.Right > mepPhai)
                    c.Width = Math.Max(80, mepPhai - c.Left);

                if (c is GroupBox || c is Panel)
                    ThuGonControlTranMepPhai(c);
            }
        }

        // ================= TAB 5: ĐĂNG TẢI LÊN PHẦN LUYỆN TẬP =================
        private void KhoiTaoNutLuyenTap()
        {
            btnDangLuyenTap = new Button
            {
                Text = "Đăng tải lên phần luyện tập",
                Size = new Size(200, btnXemChiTietDe.Height),
                Location = new Point(btnXemChiTietDe.Right + 6, btnXemChiTietDe.Top),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDangLuyenTap.FlatAppearance.BorderSize = 0;
            btnDangLuyenTap.Click += BtnDangLuyenTap_Click;
            tabPage5.Controls.Add(btnDangLuyenTap);
            btnDangLuyenTap.BringToFront();

            lsvDeThi.SelectedIndexChanged += (s, e) => CapNhatNutLuyenTap();
        }

        private void DamBaoCotLuyenTap()
        {
            if (lsvDeThi.Columns.Count == CotLuyenTap)
                lsvDeThi.Columns.Add("Luyện tập", 85);
        }

        /// <summary>Gọi sau LoadDanhSachDeThi: điền cột "Luyện tập" cho từng đề.</summary>
        private void DienCotLuyenTap()
        {
            DamBaoCotLuyenTap();
            foreach (ListViewItem item in lsvDeThi.Items)
            {
                bool luyenTap = item.Tag is System.Data.DataRow row
                                && row.Table.Columns.Contains("Cho_Luyen_Tap")
                                && row["Cho_Luyen_Tap"] != DBNull.Value
                                && Convert.ToBoolean(row["Cho_Luyen_Tap"]);
                while (item.SubItems.Count <= CotLuyenTap) item.SubItems.Add("");
                item.SubItems[CotLuyenTap].Text = luyenTap ? "Đã đăng" : "";
            }
            CapNhatNutLuyenTap();
        }

        private void CapNhatNutLuyenTap()
        {
            if (btnDangLuyenTap == null) return;
            bool laAdmin = LaAdmin();
            btnDangLuyenTap.Visible = laAdmin;
            if (!laAdmin) return;

            string maDe = lsvDeThi.SelectedItems.Count > 0 ? lsvDeThi.SelectedItems[0].Text.Trim() : "";
            if (string.IsNullOrWhiteSpace(maDe))
            {
                btnDangLuyenTap.Enabled = false;
                btnDangLuyenTap.Text = "Đăng tải lên phần luyện tập";
                return;
            }

            bool dangLuyenTap = lsvDeThi.SelectedItems[0].SubItems.Count > CotLuyenTap
                                && lsvDeThi.SelectedItems[0].SubItems[CotLuyenTap].Text != "";
            bool daDuyet = ExamConfigBUS.LaTrangThaiDaDuyet(lsvDeThi.SelectedItems[0].SubItems[8].Text);

            btnDangLuyenTap.Text = dangLuyenTap ? "Gỡ khỏi phần luyện tập" : "Đăng tải lên phần luyện tập";
            btnDangLuyenTap.BackColor = dangLuyenTap ? Color.Gray : Color.DarkOrange;
            btnDangLuyenTap.Enabled = dangLuyenTap || daDuyet;
        }

        private void BtnDangLuyenTap_Click(object? sender, EventArgs e)
        {
            if (lsvDeThi.SelectedItems.Count == 0) return;
            string maDe = lsvDeThi.SelectedItems[0].Text.Trim();

            bool dangLuyenTap = examConfigBUS.LaDeLuyenTap(maDe);
            string hoi = dangLuyenTap
                ? $"Gỡ đề '{maDe}' khỏi phần luyện tập? Lịch sử luyện tập cũ của sinh viên vẫn được giữ."
                : $"Đăng tải đề '{maDe}' lên phần luyện tập?\n\n• Đề vẫn giữ nguyên trong kỳ thi chính thức.\n• Sinh viên được luyện tập không giới hạn lượt và xem chi tiết bài làm.\n• Kết quả luyện tập không tính vào điểm học tập.";
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = examConfigBUS.DangTaiHoacGoLuyenTap(maDe, LaAdmin());
            MessageBox.Show(res.msg, res.ok ? "Thành công" : "Thông báo", MessageBoxButtons.OK,
                res.ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (!res.ok) return;

            LoadDanhSachDeThi();
            foreach (ListViewItem item in lsvDeThi.Items)
            {
                if (string.Equals(item.Text.Trim(), maDe, StringComparison.OrdinalIgnoreCase))
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    break;
                }
            }
        }

        // ================= TAB 6: TÀI LIỆU HƯỚNG DẪN =================
        private void KhoiTaoTabTaiLieu()
        {
            tabTaiLieu = new TabPage("6. Tài liệu hướng dẫn") { Name = "tabPageTaiLieu", BackColor = Color.White };

            // ----- Form nhập bên trái -----
            var grp = new GroupBox { Text = "Đăng tải tài liệu cho sinh viên", Dock = DockStyle.Left, Width = 340, Padding = new Padding(10) };
            var tbl = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtTenTL = new TextBox { Dock = DockStyle.Fill };
            cmbMonTL = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNamHocTL = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
            cmbHocKyTL = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
            cmbLoaiTL = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLoaiTL.Items.AddRange(new object[] { MonBUS.LoaiPDF, MonBUS.LoaiVideo });
            cmbLoaiTL.SelectedIndex = 0;
            txtNguonTL = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Chọn file PDF / video, hoặc dán link video" };
            var btnChonFile = new Button { Text = "Chọn file...", Dock = DockStyle.Fill, Height = 28 };

            void Dong(string nhan, Control c)
            {
                tbl.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 0, 0) });
                c.Margin = new Padding(0, 4, 0, 4);
                tbl.Controls.Add(c);
            }
            Dong("Tên tài liệu:", txtTenTL);
            Dong("Môn học:", cmbMonTL);
            Dong("Năm học:", cmbNamHocTL);
            Dong("Học kỳ:", cmbHocKyTL);
            Dong("Loại:", cmbLoaiTL);
            Dong("File / Link:", txtNguonTL);
            Dong("", btnChonFile);

            var btnDangTai = NutTL("Đăng tải", Color.DodgerBlue);
            var btnLamMoi = NutTL("Làm mới", Color.Gray);
            var pnlNutTrai = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(0, 8, 0, 0) };
            pnlNutTrai.Controls.AddRange(new Control[] { btnDangTai, btnLamMoi });

            var lblHuongDan = new Label
            {
                Dock = DockStyle.Top,
                Height = 70,
                ForeColor = Color.DimGray,
                Text = "Tài liệu mới ở trạng thái 'Chờ duyệt'. Sinh viên chỉ thấy tài liệu sau khi Admin duyệt.\nPDF: chọn file .pdf. Video: chọn file video hoặc dán link http(s)."
            };

            grp.Controls.Add(lblHuongDan);
            grp.Controls.Add(pnlNutTrai);
            grp.Controls.Add(tbl);

            // ----- Danh sách bên phải -----
            cmbLocTrangThaiTL = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Margin = new Padding(0, 4, 12, 0) };
            cmbLocTrangThaiTL.Items.AddRange(new object[] { "Tất cả", MonBUS.ChoDuyet, MonBUS.DaDuyet, MonBUS.TuChoi });
            cmbLocTrangThaiTL.SelectedIndex = 0;
            var pnlLoc = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10, 6, 0, 0) };
            pnlLoc.Controls.Add(new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(0, 8, 6, 0) });
            pnlLoc.Controls.Add(cmbLocTrangThaiTL);

            lsvTaiLieu = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                HideSelection = false
            };
            foreach (var (ten, rong) in new[] { ("Mã", 50), ("Tên tài liệu", 220), ("Môn", 140), ("Năm học", 90), ("Học kỳ", 90),
                                                 ("Loại", 60), ("GV", 70), ("Trạng thái", 90), ("Ngày tải", 120) })
                lsvTaiLieu.Columns.Add(ten, rong);

            var btnMo = NutTL("Mở tài liệu", Color.SeaGreen);
            var btnXoa = NutTL("Xóa", Color.Firebrick);
            btnDuyetTL = NutTL("Duyệt", Color.ForestGreen);
            btnTuChoiTL = NutTL("Từ chối", Color.DarkOrange);
            var pnlNutPhai = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(10, 6, 0, 0) };
            pnlNutPhai.Controls.AddRange(new Control[] { btnMo, btnXoa, btnDuyetTL, btnTuChoiTL });

            var pnlPhai = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            pnlPhai.Controls.Add(lsvTaiLieu);
            pnlPhai.Controls.Add(pnlNutPhai);
            pnlPhai.Controls.Add(pnlLoc);

            tabTaiLieu.Controls.Add(pnlPhai);
            tabTaiLieu.Controls.Add(grp);
            tabControl1.TabPages.Add(tabTaiLieu);

            // ----- Sự kiện -----
            btnChonFile.Click += (s, e) => ChonFileTaiLieu();
            btnDangTai.Click += (s, e) => DangTaiTaiLieu();
            btnLamMoi.Click += (s, e) => LamMoiFormTaiLieu();
            cmbLocTrangThaiTL.SelectedIndexChanged += (s, e) => LoadDanhSachTaiLieu();
            btnMo.Click += (s, e) => { if (TaiLieuDangChon() is TaiLieuDTO tl) FormSinhVien.MoTaiLieu(tl, this); };
            lsvTaiLieu.DoubleClick += (s, e) => { if (TaiLieuDangChon() is TaiLieuDTO tl) FormSinhVien.MoTaiLieu(tl, this); };
            btnXoa.Click += (s, e) => XoaTaiLieu();
            btnDuyetTL.Click += (s, e) => DuyetTaiLieu(true);
            btnTuChoiTL.Click += (s, e) => DuyetTaiLieu(false);
            tabControl1.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl1.SelectedTab == tabTaiLieu) { NapComboTaiLieu(); LoadDanhSachTaiLieu(); }
            };
        }

        private static Button NutTL(string text, Color bg)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(105, 30),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        /// <summary>Gọi trong FormGiaoVien_Load sau khi phân quyền.</summary>
        private void PhanQuyenTaiLieu()
        {
            bool laAdmin = LaAdmin();
            btnDuyetTL.Visible = laAdmin;
            btnTuChoiTL.Visible = laAdmin;
            CapNhatNutLuyenTap();
        }

        private void NapComboTaiLieu()
        {
            string monCu = (cmbMonTL.SelectedItem as MonDTO)?.MaMon ?? "";
            cmbMonTL.DisplayMember = "TenMon";
            cmbMonTL.Items.Clear();
            foreach (var m in adminBUS.LayDanhSachMon()) cmbMonTL.Items.Add(m);
            for (int i = 0; i < cmbMonTL.Items.Count; i++)
                if (((MonDTO)cmbMonTL.Items[i]!).MaMon == monCu) cmbMonTL.SelectedIndex = i;
            if (cmbMonTL.SelectedIndex < 0 && cmbMonTL.Items.Count > 0) cmbMonTL.SelectedIndex = 0;

            string nhCu = cmbNamHocTL.Text, hkCu = cmbHocKyTL.Text;
            cmbNamHocTL.Items.Clear();
            foreach (var nh in adminBUS.DocDSNamHoc()) cmbNamHocTL.Items.Add(nh);
            cmbHocKyTL.Items.Clear();
            foreach (var hk in adminBUS.DocDSHocKy()) cmbHocKyTL.Items.Add(hk);
            cmbNamHocTL.Text = string.IsNullOrWhiteSpace(nhCu) && cmbNamHocTL.Items.Count > 0 ? cmbNamHocTL.Items[0]!.ToString() : nhCu;
            cmbHocKyTL.Text = string.IsNullOrWhiteSpace(hkCu) && cmbHocKyTL.Items.Count > 0 ? cmbHocKyTL.Items[0]!.ToString() : hkCu;
        }

        private void LoadDanhSachTaiLieu()
        {
            try
            {
                string tt = cmbLocTrangThaiTL.SelectedItem?.ToString() ?? "Tất cả";
                var ds = LaAdmin() ? monbus.LayTatCaTaiLieu(tt) : monbus.LayTaiLieuCuaGV(MaNguoiDungDangNhap, tt);

                lsvTaiLieu.BeginUpdate();
                lsvTaiLieu.Items.Clear();
                foreach (var tl in ds)
                {
                    var item = new ListViewItem(tl.MaTL.ToString());
                    item.SubItems.Add(tl.TenTL);
                    item.SubItems.Add(tl.TenMon);
                    item.SubItems.Add(tl.NamHoc);
                    item.SubItems.Add(tl.HocKy);
                    item.SubItems.Add(tl.Loai);
                    item.SubItems.Add(tl.MaGV);
                    item.SubItems.Add(tl.TrangThai);
                    item.SubItems.Add(tl.NgayTai.ToString("dd/MM/yyyy HH:mm"));
                    item.ForeColor = tl.TrangThai == MonBUS.DaDuyet ? Color.DarkGreen
                                   : tl.TrangThai == MonBUS.TuChoi ? Color.Firebrick : Color.Black;
                    item.Tag = tl;
                    lsvTaiLieu.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách tài liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lsvTaiLieu.EndUpdate();
            }
        }

        private TaiLieuDTO? TaiLieuDangChon()
        {
            if (lsvTaiLieu.SelectedItems.Count == 0 || lsvTaiLieu.SelectedItems[0].Tag is not TaiLieuDTO tl)
            {
                MessageBox.Show("Vui lòng chọn một tài liệu trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return tl;
        }

        private void ChonFileTaiLieu()
        {
            bool laPdf = cmbLoaiTL.SelectedItem?.ToString() == MonBUS.LoaiPDF;
            using var ofd = new OpenFileDialog
            {
                Title = laPdf ? "Chọn file PDF" : "Chọn video hướng dẫn",
                Filter = laPdf ? "PDF (*.pdf)|*.pdf" : "Video (*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.webm;*.m4v)|*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.webm;*.m4v"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            txtNguonTL.Text = ofd.FileName;
            if (string.IsNullOrWhiteSpace(txtTenTL.Text))
                txtTenTL.Text = System.IO.Path.GetFileNameWithoutExtension(ofd.FileName);
        }

        private void DangTaiTaiLieu()
        {
            var mon = cmbMonTL.SelectedItem as MonDTO;
            try
            {
                Cursor = Cursors.WaitCursor;
                var res = monbus.DangTaiTaiLieu(txtTenTL.Text, mon?.MaMon ?? "", cmbNamHocTL.Text, cmbHocKyTL.Text,
                    cmbLoaiTL.SelectedItem?.ToString() ?? "", txtNguonTL.Text, LayMaGVDangNhap());
                Cursor = Cursors.Default;
                MessageBox.Show(res.msg, res.ok ? "Thành công" : "Thông báo", MessageBoxButtons.OK,
                    res.ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (!res.ok) return;
                LamMoiFormTaiLieu();
                LoadDanhSachTaiLieu();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Lỗi khi đăng tải tài liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiFormTaiLieu()
        {
            txtTenTL.Clear();
            txtNguonTL.Clear();
            cmbLoaiTL.SelectedIndex = 0;
            lsvTaiLieu.SelectedItems.Clear();
        }

        private void XoaTaiLieu()
        {
            if (TaiLieuDangChon() is not TaiLieuDTO tl) return;
            if (MessageBox.Show($"Xóa tài liệu '{tl.TenTL}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            var res = monbus.XoaTaiLieu(tl.MaTL, LayMaGVDangNhap(), LaAdmin());
            MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, res.ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.ok) LoadDanhSachTaiLieu();
        }

        private void DuyetTaiLieu(bool chapNhan)
        {
            if (TaiLieuDangChon() is not TaiLieuDTO tl) return;
            var res = monbus.DuyetTaiLieu(tl.MaTL, LaAdmin(), chapNhan);
            MessageBox.Show(res.msg, "Thông báo", MessageBoxButtons.OK, res.ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.ok) LoadDanhSachTaiLieu();
        }
    }
}