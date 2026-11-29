using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
    }
}