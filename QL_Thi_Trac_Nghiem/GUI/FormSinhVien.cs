using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Windows.Forms;
using QL_Thi_Trac_Nghiem.BUS;
using QL_Thi_Trac_Nghiem.DAO;
using QL_Thi_Trac_Nghiem.DTO;

namespace QL_Thi_Trac_Nghiem.GUI
{
    public partial class FormSinhVien : Form
    {
        private readonly BaiThiBUS baiThiBUS = new BaiThiBUS();
        private readonly ExamConfigBUS examConfigBUS = new ExamConfigBUS();
        private readonly AdminDAO adminDAO = new AdminDAO();
        private string maSVHienTai = "SV01";
        private string hoTenSVHienTai = "";
        private Panel? pnlHeader;
        private bool dangSapXepGiaoDien;

        public FormSinhVien()
        {
            InitializeComponent();
            ApDungGiaoDienDongBo();
            GanSuKien();
            KhoiTaoCacTabHocTap();
            this.Load += FormSinhVien_Load;
        }

        public FormSinhVien(string maSV, string hoTen = "") : this()
        {
            if (!string.IsNullOrWhiteSpace(maSV))
                this.maSVHienTai = maSV.Trim();
            this.hoTenSVHienTai = (hoTen ?? "").Trim();
        }

        private void GanSuKien()
        {
            cmbChonKyThi.SelectedIndexChanged += LocDanhSachDeThi_Changed;
            cmbNamHocSV.SelectedIndexChanged += LocDanhSachDeThi_Changed;
            cmbMonThiSV.SelectedIndexChanged += LocDanhSachDeThi_Changed;
            btnTaiLaiDeThi.Click += (s, e) => TaiDanhSachDeThi();
            btnBatDauLamBai.Click += BtnBatDauLamBai_Click;
            btnDangXuatSV.Click += (s, e) => this.Close();

            lsvLichSuBaiThi.SelectedIndexChanged += LsvLichSuBaiThi_SelectedIndexChanged;
            btnXuatPDFBangDiem.Click += BtnXuatPDFBangDiem_Click;

            tabControl1.SelectedIndexChanged -= TabControl1_SelectedIndexChanged;
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        }

        private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SapXepLaiGiaoDien();

            if (tabControl1.SelectedTab == tabPage1)
                TaiDanhSachDeThi();
            else if (tabControl1.SelectedTab == tabPage2)
                TaiLichSuBaiThi();
        }

        private void FormSinhVien_Load(object sender, EventArgs e)
        {
            SapXepLaiGiaoDien();
            DongBoKetNoi();
            examConfigBUS.DongBoTrangThaiDeThi();
            NapThongTinSinhVien();
            NapBoLocComboBox();
            NapBoLocHocTap();
            TaiDanhSachDeThi();
            TaiLichSuBaiThi();
        }

        private static void DongBoKetNoi()
        {
            if (!string.IsNullOrWhiteSpace(DataProvider.ConnectionString)) return;
            try
            {
                using SqlConnection conn = MyConnection.GetConnection();
                if (!string.IsNullOrWhiteSpace(conn.ConnectionString))
                    DataProvider.ConnectionString = conn.ConnectionString;
            }
            catch
            {
                // Bỏ qua nếu chưa có kết nối
            }
        }

        private void NapThongTinSinhVien()
        {
            var dsSV = adminDAO.DocDSSV();
            var sv = dsSV.Find(x => string.Equals(x.MaSV, maSVHienTai, StringComparison.OrdinalIgnoreCase));
            if (sv != null)
            {
                txtThongTinSV.Text = sv.MaSV;
                txtHoTenSV.Text = $"{sv.HoLot} {sv.Ten}".Trim();
            }
            else
            {
                txtThongTinSV.Text = maSVHienTai;
                txtHoTenSV.Text = string.IsNullOrEmpty(hoTenSVHienTai) ? "Sinh viên dự thi" : hoTenSVHienTai;
            }
            txtNgayThi.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void NapBoLocComboBox()
        {
            cmbChonKyThi.Items.Clear();
            cmbChonKyThi.Items.Add("Tất cả");
            foreach (var hk in adminDAO.GetDanhSachHocKy()) cmbChonKyThi.Items.Add(hk);
            cmbChonKyThi.SelectedIndex = 0;

            cmbNamHocSV.Items.Clear();
            cmbNamHocSV.Items.Add("Tất cả");
            foreach (var nh in adminDAO.GetDanhSachNamHoc()) cmbNamHocSV.Items.Add(nh);
            cmbNamHocSV.SelectedIndex = 0;

            cmbMonThiSV.Items.Clear();
            cmbMonThiSV.Items.Add("Tất cả");
            foreach (var m in adminDAO.GetAllMon()) cmbMonThiSV.Items.Add(m.TenMon);
            cmbMonThiSV.SelectedIndex = 0;
        }

        private void LocDanhSachDeThi_Changed(object sender, EventArgs e)
        {
            TaiDanhSachDeThi();
        }

        private List<ThongKeDeThiDTO> LayDanhSachDeThiHopLeChoSV(string kyThi, string namHoc, string monHoc)
        {
            DongBoKetNoi();
            return examConfigBUS.LayDanhSachDeThiHopLeChoSV(kyThi, namHoc, monHoc);
        }

        private void TaiDanhSachDeThi()
        {
            lsvDanhSachBaiThi.Items.Clear();
            txtNgayThi.Text = DateTime.Now.ToString("dd/MM/yyyy");
            string kyThi = cmbChonKyThi.SelectedItem?.ToString() ?? "Tất cả";
            string namHoc = cmbNamHocSV.SelectedItem?.ToString() ?? "Tất cả";
            string monHoc = cmbMonThiSV.SelectedItem?.ToString() ?? "Tất cả";

            var dsDe = LayDanhSachDeThiHopLeChoSV(kyThi, namHoc, monHoc);

            var daThiSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dsDaThi = baiThiBUS.LayLichSuBaiThiSV(txtThongTinSV.Text.Trim()) ?? new List<BaiThiDTO>();
            foreach (var bt in dsDaThi)
            {
                if (!string.IsNullOrWhiteSpace(bt.MaDe))
                    daThiSet.Add(bt.MaDe.Trim());
            }

            foreach (var de in dsDe)
            {
                if (!string.IsNullOrWhiteSpace(de.MaDe) && daThiSet.Contains(de.MaDe.Trim()))
                    continue; // ẩn đề đã thi / đang thi — chỉ xem lại ở Lịch sử

                ListViewItem item = new ListViewItem(de.MaDe);
                item.SubItems.Add(de.TenMon);
                item.SubItems.Add(de.HocKy);
                item.SubItems.Add(de.NamHoc);
                item.SubItems.Add(de.SoCauHoi.ToString());
                item.SubItems.Add(de.ThoiGian.ToString());
                item.Tag = de;
                lsvDanhSachBaiThi.Items.Add(item);
            }
        }

        private void BtnBatDauLamBai_Click(object sender, EventArgs e)
        {
            if (lsvDanhSachBaiThi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đề thi trong danh sách để bắt đầu làm bài!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ThongKeDeThiDTO deChon = (ThongKeDeThiDTO)lsvDanhSachBaiThi.SelectedItems[0].Tag;

            // Kiểm tra lại lần nữa ngay thời điểm bấm bắt đầu làm bài
            var dsHopLe = LayDanhSachDeThiHopLeChoSV("Tất cả", "Tất cả", "Tất cả");
            if (!dsHopLe.Exists(x => string.Equals(x.MaDe, deChon.MaDe, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Đề thi chưa đến ngày mở hoặc đã hết hạn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaiDanhSachDeThi();
                return;
            }

            using (FormLamBaiThi frmThi = new FormLamBaiThi(txtThongTinSV.Text.Trim(), deChon.MaDe, deChon.TenMon, deChon.ThoiGian))
            {
                this.Hide();
                var res = frmThi.ShowDialog();
                this.Show();

                if (res == DialogResult.OK && frmThi.KetQuaSauKhiNop != null)
                {
                    TaiDanhSachDeThi();
                    TaiLichSuBaiThi();
                    tabControl1.SelectedTab = tabPage2;

                    foreach (ListViewItem item in lsvLichSuBaiThi.Items)
                    {
                        if (item.Text == frmThi.KetQuaSauKhiNop.MaBT)
                        {
                            item.Selected = true;
                            item.EnsureVisible();
                            break;
                        }
                    }
                }
            }
        }

        // ================= PHẦN RESULT-FE: XEM KẾT QUẢ BÀI THI =================
        private void TaiLichSuBaiThi()
        {
            lsvLichSuBaiThi.Items.Clear();
            var dsLichSu = baiThiBUS.LayLichSuBaiThiSV(txtThongTinSV.Text.Trim());
            foreach (var bt in dsLichSu)
            {
                ListViewItem item = new ListViewItem(bt.MaBT);
                item.SubItems.Add(bt.MaDe);
                item.SubItems.Add(bt.TenMon);
                item.SubItems.Add(bt.ThoiGianBatDau.ToString("dd/MM/yyyy HH:mm:ss"));
                item.SubItems.Add(bt.ThoiGianKetThuc.ToString("dd/MM/yyyy HH:mm:ss"));
                item.SubItems.Add(bt.SoCauDung.ToString());
                item.SubItems.Add(bt.SoCauSai.ToString());
                item.SubItems.Add(bt.TongDiem.ToString("0.00"));
                item.Tag = bt;
                lsvLichSuBaiThi.Items.Add(item);
            }
        }

        private void LsvLichSuBaiThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvLichSuBaiThi.SelectedItems.Count == 0) return;

            BaiThiDTO bt = (BaiThiDTO)lsvLichSuBaiThi.SelectedItems[0].Tag;
            txtTongDiem.Text = bt.TongDiem.ToString("0.00");
            txtSoCauDung.Text = bt.SoCauDung.ToString();
            txtSoCauSai.Text = bt.SoCauSai.ToString();
        }

        private void BtnXuatPDFBangDiem_Click(object sender, EventArgs e)
        {
            if (lsvLichSuBaiThi.Items.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu lịch sử bài thi để in bảng điểm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.Landscape = false;
            pd.PrintPage += (s, ev) =>
            {
                Font fTitle = new Font("Segoe UI", 16, FontStyle.Bold);
                Font fHeader = new Font("Segoe UI", 10, FontStyle.Bold);
                Font fBody = new Font("Segoe UI", 10, FontStyle.Regular);
                float y = 50;

                ev.Graphics.DrawString("BẢNG ĐIỂM KẾT QUẢ THI TRẮC NGHIỆM", fTitle, Brushes.DarkBlue, 160, y);
                y += 45;
                ev.Graphics.DrawString($"Mã sinh viên: {txtThongTinSV.Text}          Họ và tên: {txtHoTenSV.Text}", fHeader, Brushes.Black, 60, y);
                y += 25;
                ev.Graphics.DrawString($"Ngày xuất phiếu: {DateTime.Now:dd/MM/yyyy HH:mm}", fBody, Brushes.Black, 60, y);
                y += 35;

                ev.Graphics.DrawString("Mã BT", fHeader, Brushes.Black, 60, y);
                ev.Graphics.DrawString("Mã Đề", fHeader, Brushes.Black, 150, y);
                ev.Graphics.DrawString("Môn Học", fHeader, Brushes.Black, 230, y);
                ev.Graphics.DrawString("Đúng/Sai", fHeader, Brushes.Black, 430, y);
                ev.Graphics.DrawString("Tổng Điểm", fHeader, Brushes.Black, 530, y);
                ev.Graphics.DrawString("Ngày Thi", fHeader, Brushes.Black, 630, y);
                y += 25;
                ev.Graphics.DrawLine(Pens.Black, 60, y, 750, y);
                y += 10;

                foreach (ListViewItem item in lsvLichSuBaiThi.Items)
                {
                    BaiThiDTO bt = (BaiThiDTO)item.Tag;
                    ev.Graphics.DrawString(bt.MaBT, fBody, Brushes.Black, 60, y);
                    ev.Graphics.DrawString(bt.MaDe, fBody, Brushes.Black, 150, y);
                    ev.Graphics.DrawString(bt.TenMon, fBody, Brushes.Black, 230, y);
                    ev.Graphics.DrawString($"{bt.SoCauDung} / {bt.SoCauSai}", fBody, Brushes.Black, 430, y);
                    ev.Graphics.DrawString(bt.TongDiem.ToString("0.00"), fHeader, Brushes.Red, 540, y);
                    ev.Graphics.DrawString(bt.ThoiGianKetThuc.ToString("dd/MM/yyyy"), fBody, Brushes.Black, 630, y);
                    y += 28;
                }
            };

            PrintDialog dlg = new PrintDialog { Document = pd };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            TaiLichSuBaiThi();
        }

        // ================= GIAO DIỆN ĐỒNG BỘ =================
        private void ApDungGiaoDienDongBo()
        {
            this.Size = new Size(1080, 680);
            this.MinimumSize = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9.5F);
            this.Text = "Kỳ thi trắc nghiệm - Sinh viên";

            tabControl1.Font = new Font("Segoe UI", 9.5F);
            foreach (TabPage tp in tabControl1.TabPages)
            {
                tp.BackColor = Color.White;
                tp.Padding = new Padding(0);
            }

            void StyleButton(Button btn, Color bg, Color fg, bool bold = true)
            {
                btn.BackColor = bg;
                btn.ForeColor = fg;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular);
                btn.Height = 30;
                btn.Cursor = Cursors.Hand;
            }

            Color colTextDark = Color.FromArgb(30, 41, 59);
            StyleButton(btnBatDauLamBai, Color.DodgerBlue, Color.White);
            StyleButton(btnDangXuatSV, Color.Firebrick, Color.White);
            StyleButton(btnTaiLaiDeThi, Color.WhiteSmoke, colTextDark, false);
            StyleButton(btnXuatPDFBangDiem, Color.ForestGreen, Color.White);

            void StyleListView(ListView lv)
            {
                lv.BackColor = Color.White;
                lv.Font = new Font("Segoe UI", 9.5F);
                lv.FullRowSelect = true;
                lv.GridLines = true;
                lv.BorderStyle = BorderStyle.FixedSingle;
            }

            StyleListView(lsvDanhSachBaiThi);
            StyleListView(lsvLichSuBaiThi);

            void StyleReadOnly(TextBox tb)
            {
                tb.ReadOnly = true;
                tb.BackColor = Color.FromArgb(241, 245, 249);
                tb.ForeColor = Color.FromArgb(15, 23, 42);
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            StyleReadOnly(txtThongTinSV);
            StyleReadOnly(txtHoTenSV);
            StyleReadOnly(txtNgayThi);
            StyleReadOnly(txtTongDiem);
            StyleReadOnly(txtSoCauDung);
            StyleReadOnly(txtSoCauSai);

            txtTongDiem.BackColor = Color.AliceBlue;
            txtTongDiem.ForeColor = Color.DarkBlue;
            txtTongDiem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            Color colHeaderBack = Color.FromArgb(235, 243, 255);
            Color colHeaderText = Color.FromArgb(20, 60, 130);

            Panel header = new Panel
            {
                BackColor = colHeaderBack,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlHeader = header;
            Controls.Add(header);

            foreach (Label lbl in new[] { label1, label12, label3 })
            {
                lbl.ForeColor = colHeaderText;
                lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            header.Controls.Add(label1);
            header.Controls.Add(txtThongTinSV);
            header.Controls.Add(label12);
            header.Controls.Add(txtHoTenSV);
            header.Controls.Add(label3);
            header.Controls.Add(txtNgayThi);
            header.Controls.Add(btnDangXuatSV);

            tabControl1.SizeChanged -= TabControl1_SizeChanged_Layout;
            tabControl1.SizeChanged += TabControl1_SizeChanged_Layout;

            this.Resize -= FormSinhVien_Resize_Layout;
            this.Resize += FormSinhVien_Resize_Layout;

            SapXepLaiGiaoDien();
        }

        private void FormSinhVien_Resize_Layout(object? sender, EventArgs e) => SapXepLaiGiaoDien();

        private void TabControl1_SizeChanged_Layout(object? sender, EventArgs e) => SapXepLaiGiaoDien();

        private void SapXepLaiGiaoDien()
        {
            if (pnlHeader == null || dangSapXepGiaoDien) return;
            dangSapXepGiaoDien = true;
            try
            {
                SapXepChiTiet();
            }
            finally
            {
                dangSapXepGiaoDien = false;
            }
        }

        private void SapXepChiTiet()
        {
            Panel header = pnlHeader!;
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            header.SetBounds(12, 12, Math.Max(600, w - 24), 56);
            label1.Location = new Point(16, 19);
            txtThongTinSV.SetBounds(116, 15, 110, 25);
            label12.Location = new Point(244, 19);
            txtHoTenSV.SetBounds(322, 15, 220, 25);
            label3.Location = new Point(558, 19);
            txtNgayThi.SetBounds(626, 15, 120, 25);
            btnDangXuatSV.SetBounds(header.Width - 108, 13, 92, 30);

            tabControl1.SetBounds(12, 76, Math.Max(600, w - 24), Math.Max(400, h - 88));

            // ----- TAB 1: DANH SÁCH ĐỀ THI -----
            int w1 = tabControl1.DisplayRectangle.Width;
            int h1 = tabControl1.DisplayRectangle.Height;

            label2.Location = new Point(18, 18);
            cmbChonKyThi.SetBounds(128, 15, 190, 25);

            label10.Location = new Point(18, 56);
            cmbNamHocSV.SetBounds(128, 53, 190, 25);
            label11.Location = new Point(18, 94);
            cmbMonThiSV.SetBounds(128, 91, 190, 25);

            btnTaiLaiDeThi.SetBounds(Math.Max(220, w1 - 168), 89, 150, 30);

            lsvDanhSachBaiThi.SetBounds(18, 138, Math.Max(300, w1 - 36), Math.Max(120, h1 - 200));
            btnBatDauLamBai.SetBounds(18, Math.Max(0, h1 - 46), 190, 34);

            if (lsvDanhSachBaiThi.Columns.Count >= 6)
            {
                lsvDanhSachBaiThi.Columns[0].Width = 110;
                lsvDanhSachBaiThi.Columns[1].Width = 300;
                lsvDanhSachBaiThi.Columns[2].Width = 170;
                lsvDanhSachBaiThi.Columns[3].Width = 170;
                lsvDanhSachBaiThi.Columns[4].Width = 110;
                lsvDanhSachBaiThi.Columns[5].Width = 120;
            }

            // ----- TAB 2: LỊCH SỬ & KẾT QUẢ -----
            int w2 = tabControl1.DisplayRectangle.Width;
            int h2 = tabControl1.DisplayRectangle.Height;

            label4.Location = new Point(18, 14);
            label5.Location = new Point(18, 52);
            txtTongDiem.SetBounds(110, 48, 110, 27);
            label6.Location = new Point(252, 52);
            txtSoCauDung.SetBounds(344, 48, 90, 25);
            label7.Location = new Point(468, 52);
            txtSoCauSai.SetBounds(550, 48, 90, 25);

            btnXuatPDFBangDiem.SetBounds(Math.Max(220, w2 - 208), 46, 190, 32);

            lsvLichSuBaiThi.SetBounds(18, 92, Math.Max(300, w2 - 36), Math.Max(140, h2 - 110));

            if (lsvLichSuBaiThi.Columns.Count >= 8)
            {
                lsvLichSuBaiThi.Columns[0].Width = 100;
                lsvLichSuBaiThi.Columns[1].Width = 90;
                lsvLichSuBaiThi.Columns[2].Width = 190;
                lsvLichSuBaiThi.Columns[3].Width = 165;
                lsvLichSuBaiThi.Columns[4].Width = 165;
                lsvLichSuBaiThi.Columns[5].Width = 100;
                lsvLichSuBaiThi.Columns[6].Width = 100;
                lsvLichSuBaiThi.Columns[7].Width = 100;
            }
        }

        // ======================================================================
        // Các tab bổ sung cho sinh viên: Luyện tập, Lịch sử luyện tập, Tài liệu học tập.
        // Được dựng bằng code (Dock layout) để không phải sửa FormSinhVien.Designer.cs.
        // ======================================================================
        private readonly AdminBUS adminBUS = new AdminBUS();
        private readonly MonBUS monBUS = new MonBUS();

        private TabPage tabLuyenTap = null!;
        private TabPage tabLichSuLuyenTap = null!;
        private TabPage tabTaiLieu = null!;

        private ComboBox cmbKyThiLT = null!, cmbNamHocLT = null!, cmbMonLT = null!;
        private ListView lsvDeLuyenTap = null!;
        private ListView lsvLichSuLuyenTap = null!;

        private ComboBox cmbMonTL = null!, cmbNamHocTL = null!, cmbHocKyTL = null!;
        private ListView lsvTaiLieu = null!;
        private ListView lsvKhoaHoc = null!;
        private Label lblKhoaHocHoanThanh = null!;

        private bool dangNapBoLocHocTap;

        private void KhoiTaoCacTabHocTap()
        {
            // ----- TAB 3: DANH SÁCH LUYỆN TẬP -----
            tabLuyenTap = new TabPage("3. Danh sách luyện tập") { BackColor = Color.White };
            cmbKyThiLT = TaoCombo(); cmbNamHocLT = TaoCombo(); cmbMonLT = TaoCombo();
            var btnLamMoiLT = TaoNut("Làm mới danh sách", Color.WhiteSmoke, Color.FromArgb(30, 41, 59), 150);
            var pnlLocLT = TaoThanhLoc(("Kỳ thi:", cmbKyThiLT), ("Năm học:", cmbNamHocLT), ("Môn:", cmbMonLT));
            pnlLocLT.Controls.Add(btnLamMoiLT);

            lsvDeLuyenTap = TaoListView(("Mã đề", 110), ("Môn học", 260), ("Kỳ thi", 150), ("Năm học", 130),
                                        ("Số câu hỏi", 100), ("Thời gian (phút)", 120), ("Số lần đã luyện", 130));
            var btnBatDauLT = TaoNut("Bắt đầu luyện tập", Color.DodgerBlue, Color.White, 190);
            var lblGhiChuLT = new Label
            {
                AutoSize = true,
                ForeColor = Color.DimGray,
                Margin = new Padding(12, 10, 0, 0),
                Text = "Luyện tập không giới hạn số lượt, kết quả không tính vào điểm học tập."
            };
            DungTab(tabLuyenTap, pnlLocLT, lsvDeLuyenTap, TaoThanhNut(btnBatDauLT, lblGhiChuLT));

            // ----- TAB 4: LỊCH SỬ LUYỆN TẬP -----
            tabLichSuLuyenTap = new TabPage("4. Lịch sử luyện tập") { BackColor = Color.White };
            lsvLichSuLuyenTap = TaoListView(("Mã bài làm", 150), ("Mã đề", 100), ("Môn học", 200), ("Bắt đầu", 150),
                                            ("Nộp bài", 150), ("Đúng", 70), ("Sai", 70), ("Điểm", 80));
            var btnXemChiTietLT = TaoNut("Xem chi tiết bài làm", Color.ForestGreen, Color.White, 190);
            var btnLamMoiLS = TaoNut("Làm mới", Color.WhiteSmoke, Color.FromArgb(30, 41, 59), 100);
            var lblLS = new Label
            {
                AutoSize = true,
                Margin = new Padding(4, 8, 0, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 60, 130),
                Text = "Chọn một bài luyện tập rồi bấm 'Xem chi tiết bài làm' (hoặc nhấp đúp) để xem từng câu."
            };
            var pnlTrenLS = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(12, 6, 12, 0) };
            pnlTrenLS.Controls.Add(lblLS);
            DungTab(tabLichSuLuyenTap, pnlTrenLS, lsvLichSuLuyenTap, TaoThanhNut(btnXemChiTietLT, btnLamMoiLS));

            // ----- TAB 5: TÀI LIỆU HỌC TẬP -----
            tabTaiLieu = new TabPage("5. Tài liệu học tập") { BackColor = Color.White };
            cmbMonTL = TaoCombo(); cmbNamHocTL = TaoCombo(); cmbHocKyTL = TaoCombo();
            var pnlLocTL = TaoThanhLoc(("Môn:", cmbMonTL), ("Năm học:", cmbNamHocTL), ("Học kỳ:", cmbHocKyTL));
            lsvTaiLieu = TaoListView(("Tên tài liệu", 280), ("Môn học", 180), ("Năm học", 100), ("Học kỳ", 100),
                                     ("Loại", 70), ("Ngày đăng", 130));
            var btnMoTL = TaoNut("Mở tài liệu / video", Color.DodgerBlue, Color.White, 190);

            lblKhoaHocHoanThanh = new Label
            {
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(8, 8, 0, 0),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Text = "Đã hoàn thành 0/0 khóa học"
            };
            var lblDieuKien = new Label
            {
                Dock = DockStyle.Top,
                Height = 66,
                Padding = new Padding(8, 0, 4, 0),
                ForeColor = Color.DimGray,
                Text = $"Hoàn thành khóa học = đạt đủ {AdminBUS.SoHocKyYeuCau} học kỳ của môn. Học kỳ đạt: đã thi đủ các kỳ thi chính thức của môn trong học kỳ, điểm TB (lấy điểm cao nhất mỗi kỳ thi) ≥ {AdminBUS.DiemDatMoiKy:0.#}."
            };
            lsvKhoaHoc = TaoListView(("Môn học", 170), ("Học kỳ đạt", 90), ("Trạng thái", 110));
            var pnlKhoaHoc = new Panel { Dock = DockStyle.Right, Width = 400, Padding = new Padding(8, 0, 12, 12) };
            pnlKhoaHoc.Controls.Add(lsvKhoaHoc);
            pnlKhoaHoc.Controls.Add(lblDieuKien);
            pnlKhoaHoc.Controls.Add(lblKhoaHocHoanThanh);

            DungTab(tabTaiLieu, pnlLocTL, lsvTaiLieu, TaoThanhNut(btnMoTL), pnlKhoaHoc);

            tabControl1.TabPages.Add(tabLuyenTap);
            tabControl1.TabPages.Add(tabLichSuLuyenTap);
            tabControl1.TabPages.Add(tabTaiLieu);

            // ----- SỰ KIỆN -----
            foreach (var cb in new[] { cmbKyThiLT, cmbNamHocLT, cmbMonLT })
                cb.SelectedIndexChanged += (s, e) => { if (!dangNapBoLocHocTap) TaiDanhSachLuyenTap(); };
            foreach (var cb in new[] { cmbMonTL, cmbNamHocTL, cmbHocKyTL })
                cb.SelectedIndexChanged += (s, e) => { if (!dangNapBoLocHocTap) TaiDanhSachTaiLieu(); };

            btnLamMoiLT.Click += (s, e) => TaiDanhSachLuyenTap();
            btnBatDauLT.Click += (s, e) => BatDauLuyenTap();
            lsvDeLuyenTap.DoubleClick += (s, e) => BatDauLuyenTap();

            btnLamMoiLS.Click += (s, e) => TaiLichSuLuyenTap();
            btnXemChiTietLT.Click += (s, e) => XemChiTietLuyenTap();
            lsvLichSuLuyenTap.DoubleClick += (s, e) => XemChiTietLuyenTap();

            btnMoTL.Click += (s, e) => MoTaiLieuDangChon();
            lsvTaiLieu.DoubleClick += (s, e) => MoTaiLieuDangChon();

            tabControl1.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl1.SelectedTab == tabLuyenTap) TaiDanhSachLuyenTap();
                else if (tabControl1.SelectedTab == tabLichSuLuyenTap) TaiLichSuLuyenTap();
                else if (tabControl1.SelectedTab == tabTaiLieu) { TaiDanhSachTaiLieu(); TaiTienDoKhoaHoc(); }
            };
        }

        private void NapBoLocHocTap()
        {
            dangNapBoLocHocTap = true;
            try
            {
                var dsHocKy = adminDAO.GetDanhSachHocKy();
                var dsNamHoc = adminDAO.GetDanhSachNamHoc();
                var dsMon = adminDAO.GetAllMon().Select(m => m.TenMon).ToList();

                NapCombo(cmbKyThiLT, dsHocKy);
                NapCombo(cmbNamHocLT, dsNamHoc);
                NapCombo(cmbMonLT, dsMon);
                NapCombo(cmbMonTL, dsMon);
                NapCombo(cmbNamHocTL, dsNamHoc);
                NapCombo(cmbHocKyTL, dsHocKy);
            }
            finally
            {
                dangNapBoLocHocTap = false;
            }
        }

        // ================= LUYỆN TẬP =================
        private void TaiDanhSachLuyenTap()
        {
            try
            {
                string maSV = txtThongTinSV.Text.Trim();
                var soLanLuyen = baiThiBUS.LayLichSuLuyenTapSV(maSV)
                    .GroupBy(x => x.MaDe.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

                var dsDe = baiThiBUS.LayDanhSachDeLuyenTap(GiaTriLoc(cmbKyThiLT), GiaTriLoc(cmbNamHocLT), GiaTriLoc(cmbMonLT));

                lsvDeLuyenTap.BeginUpdate();
                lsvDeLuyenTap.Items.Clear();
                foreach (var de in dsDe)
                {
                    var item = new ListViewItem(de.MaDe);
                    item.SubItems.Add(de.TenMon);
                    item.SubItems.Add(de.HocKy);
                    item.SubItems.Add(de.NamHoc);
                    item.SubItems.Add(de.SoCauHoi.ToString());
                    item.SubItems.Add(de.ThoiGian.ToString());
                    item.SubItems.Add(soLanLuyen.TryGetValue(de.MaDe.Trim(), out int n) ? n.ToString() : "0");
                    item.Tag = de;
                    lsvDeLuyenTap.Items.Add(item);
                }
                lsvDeLuyenTap.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách luyện tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BatDauLuyenTap()
        {
            if (lsvDeLuyenTap.SelectedItems.Count == 0 || lsvDeLuyenTap.SelectedItems[0].Tag is not ThongKeDeThiDTO de)
            {
                MessageBox.Show("Vui lòng chọn một đề trong danh sách luyện tập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frm = new FormLamBaiThi(txtThongTinSV.Text.Trim(), de.MaDe, de.TenMon, de.ThoiGian, luyenTap: true))
            {
                Hide();
                var res = frm.ShowDialog();
                Show();

                TaiDanhSachLuyenTap();
                if (res == DialogResult.OK && frm.KetQuaSauKhiNop != null)
                {
                    TaiLichSuLuyenTap();
                    tabControl1.SelectedTab = tabLichSuLuyenTap;
                    foreach (ListViewItem item in lsvLichSuLuyenTap.Items)
                    {
                        if (item.Text == frm.KetQuaSauKhiNop.MaBT)
                        {
                            item.Selected = true;
                            item.EnsureVisible();
                            break;
                        }
                    }
                }
            }
        }

        private void TaiLichSuLuyenTap()
        {
            try
            {
                lsvLichSuLuyenTap.BeginUpdate();
                lsvLichSuLuyenTap.Items.Clear();
                foreach (var bt in baiThiBUS.LayLichSuLuyenTapSV(txtThongTinSV.Text.Trim()))
                {
                    var item = new ListViewItem(bt.MaBT);
                    item.SubItems.Add(bt.MaDe);
                    item.SubItems.Add(bt.TenMon);
                    item.SubItems.Add(bt.ThoiGianBatDau.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.SubItems.Add(bt.ThoiGianKetThuc.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.SubItems.Add(bt.SoCauDung.ToString());
                    item.SubItems.Add(bt.SoCauSai.ToString());
                    item.SubItems.Add(bt.TongDiem.ToString("0.00"));
                    item.Tag = bt;
                    lsvLichSuLuyenTap.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được lịch sử luyện tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lsvLichSuLuyenTap.EndUpdate();
            }
        }

        private void XemChiTietLuyenTap()
        {
            if (lsvLichSuLuyenTap.SelectedItems.Count == 0 || lsvLichSuLuyenTap.SelectedItems[0].Tag is not BaiThiDTO bt)
            {
                MessageBox.Show("Vui lòng chọn một bài luyện tập để xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var chiTiet = baiThiBUS.LayChiTietBaiLam(bt.MaBT);
            if (chiTiet.Count == 0)
            {
                MessageBox.Show("Bài làm này chưa có dữ liệu chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form frm = TaoFormChiTietBaiLam(bt, chiTiet))
                frm.ShowDialog(this);
        }

        // ================= TÀI LIỆU HỌC TẬP & KHÓA HỌC =================
        private void TaiDanhSachTaiLieu()
        {
            try
            {
                lsvTaiLieu.BeginUpdate();
                lsvTaiLieu.Items.Clear();
                foreach (var tl in monBUS.LayTaiLieuChoSV(GiaTriLoc(cmbMonTL), GiaTriLoc(cmbNamHocTL), GiaTriLoc(cmbHocKyTL)))
                {
                    var item = new ListViewItem(tl.TenTL);
                    item.SubItems.Add(tl.TenMon);
                    item.SubItems.Add(tl.NamHoc);
                    item.SubItems.Add(tl.HocKy);
                    item.SubItems.Add(tl.Loai);
                    item.SubItems.Add(tl.NgayTai.ToString("dd/MM/yyyy HH:mm"));
                    item.Tag = tl;
                    lsvTaiLieu.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được tài liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lsvTaiLieu.EndUpdate();
            }
        }

        private void TaiTienDoKhoaHoc()
        {
            try
            {
                var ds = adminBUS.LayTienDoKhoaHoc(txtThongTinSV.Text.Trim());
                lblKhoaHocHoanThanh.Text = $"Đã hoàn thành {ds.Count(x => x.HoanThanh)}/{ds.Count} khóa học";

                lsvKhoaHoc.BeginUpdate();
                lsvKhoaHoc.Items.Clear();
                foreach (var kh in ds)
                {
                    var item = new ListViewItem(kh.TenMon);
                    item.SubItems.Add(kh.TienDoText);
                    item.SubItems.Add(kh.HoanThanh ? "Hoàn thành" : "Chưa hoàn thành");
                    if (kh.HoanThanh) item.ForeColor = Color.DarkGreen;
                    lsvKhoaHoc.Items.Add(item);
                }
                lsvKhoaHoc.EndUpdate();
            }
            catch (Exception ex)
            {
                lblKhoaHocHoanThanh.Text = "Không tính được tiến độ khóa học: " + ex.Message;
            }
        }

        private void MoTaiLieuDangChon()
        {
            if (lsvTaiLieu.SelectedItems.Count == 0 || lsvTaiLieu.SelectedItems[0].Tag is not TaiLieuDTO tl)
            {
                MessageBox.Show("Vui lòng chọn một tài liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MoTaiLieu(tl, this);
        }

        /// <summary>Mở file PDF / video bằng ứng dụng mặc định, hoặc mở link bằng trình duyệt.</summary>
        internal static void MoTaiLieu(TaiLieuDTO tl, IWin32Window owner)
        {
            string? target = tl.LaLink ? tl.DuongDan : MonBUS.LayDuongDanFile(tl);
            if (target == null)
            {
                MessageBox.Show(owner, "Không tìm thấy file tài liệu trên máy chủ (có thể đã bị xóa).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Không mở được tài liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= HÀM DỰNG GIAO DIỆN =================
        private static string GiaTriLoc(ComboBox cb) => cb.SelectedItem?.ToString() ?? "Tất cả";

        private static void NapCombo(ComboBox cb, IEnumerable<string> ds)
        {
            cb.Items.Clear();
            cb.Items.Add("Tất cả");
            foreach (var x in ds) cb.Items.Add(x);
            cb.SelectedIndex = 0;
        }

        private static ComboBox TaoCombo() => new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 180,
            Margin = new Padding(0, 4, 18, 0)
        };

        private static Button TaoNut(string text, Color bg, Color fg, int width)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Margin = new Padding(0, 2, 10, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static FlowLayoutPanel TaoThanhLoc(params (string nhan, ComboBox cb)[] dsLoc)
        {
            var pnl = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(12, 10, 12, 0), WrapContents = false };
            foreach (var (nhan, cb) in dsLoc)
            {
                pnl.Controls.Add(new Label { Text = nhan, AutoSize = true, Margin = new Padding(0, 8, 6, 0) });
                pnl.Controls.Add(cb);
            }
            return pnl;
        }

        private static FlowLayoutPanel TaoThanhNut(params Control[] ds)
        {
            var pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(12, 8, 12, 8) };
            pnl.Controls.AddRange(ds);
            return pnl;
        }

        private static ListView TaoListView(params (string ten, int rong)[] cot)
        {
            var lv = new ListView
            {
                View = View.Details,
                Dock = DockStyle.Fill,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                HideSelection = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F)
            };
            foreach (var (ten, rong) in cot) lv.Columns.Add(ten, rong);
            return lv;
        }

        /// <summary>Thứ tự Dock: phần Fill được thêm đầu tiên để nằm giữa các phần Top/Bottom/Right.</summary>
        private static void DungTab(TabPage tab, Control tren, ListView giua, Control duoi, Control? phai = null)
        {
            var pnlGiua = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 4, 12, 0) };
            pnlGiua.Controls.Add(giua);
            tab.Controls.Add(pnlGiua);
            if (phai != null) tab.Controls.Add(phai);
            tab.Controls.Add(duoi);
            tab.Controls.Add(tren);
        }

        /// <summary>Hộp thoại xem chi tiết một bài làm (lịch sử luyện tập): từng câu, đáp án đã chọn, đáp án đúng.</summary>
        private static Form TaoFormChiTietBaiLam(BaiThiDTO baiThi, List<ChiTietBaiLamDTO> dsChiTiet)
        {
            var frm = new Form();
            frm.Text = $"Chi tiết bài làm {baiThi.MaBT} - {baiThi.TenMon}";
            frm.Size = new Size(1100, 650);
            frm.MinimumSize = new Size(800, 450);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.Font = new Font("Segoe UI", 9.5F);
            frm.BackColor = Color.White;

            var lblTomTat = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(12, 10, 0, 0),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 60, 130),
                Text = $"Đề: {baiThi.MaDe}    |    Điểm: {baiThi.TongDiem:0.00}    |    Đúng: {baiThi.SoCauDung}    |    Sai: {baiThi.SoCauSai}    |    Nộp lúc: {baiThi.ThoiGianKetThuc:dd/MM/yyyy HH:mm}"
            };

            var lsv = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            lsv.Columns.Add("STT", 50);
            lsv.Columns.Add("Câu hỏi", 380);
            lsv.Columns.Add("A", 120);
            lsv.Columns.Add("B", 120);
            lsv.Columns.Add("C", 120);
            lsv.Columns.Add("D", 120);
            lsv.Columns.Add("Bạn chọn", 75);
            lsv.Columns.Add("Đáp án đúng", 95);
            lsv.Columns.Add("Kết quả", 75);

            int stt = 1;
            foreach (var ct in dsChiTiet)
            {
                var item = new ListViewItem(stt++.ToString());
                item.SubItems.Add(ct.NoiDungCauHoi);
                item.SubItems.Add(ct.DapAnA);
                item.SubItems.Add(ct.DapAnB);
                item.SubItems.Add(ct.DapAnC);
                item.SubItems.Add(ct.DapAnD);
                item.SubItems.Add(string.IsNullOrWhiteSpace(ct.DapAnChon) ? "(bỏ trống)" : ct.DapAnChon);
                item.SubItems.Add(ct.DapAnDung);
                item.SubItems.Add(ct.KetQua);
                item.BackColor = ct.KetQua == "Đúng" ? Color.FromArgb(232, 248, 236) : Color.FromArgb(253, 236, 236);
                item.ToolTipText = ct.NoiDungCauHoi;
                lsv.Items.Add(item);
            }
            lsv.ShowItemToolTips = true;

            var btnDong = new Button
            {
                Text = "Đóng",
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat
            };
            btnDong.Click += (s, e) => frm.Close();

            frm.Controls.Add(lsv);
            frm.Controls.Add(lblTomTat);
            frm.Controls.Add(btnDong);
            frm.AcceptButton = btnDong;
            return frm;
        }
    }
}