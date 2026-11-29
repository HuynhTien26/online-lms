using System;
using System.Windows.Forms;

namespace QL_Thi_Trac_Nghiem.GUI
{
    public partial class FormMainAdmin : Form
    {
        public string MaNguoiDung = "";
        public string VaiTro = "";
        private Form? activeForm = null;

        public FormMainAdmin(string maND = "ADMIN", string vaiTro = "Admin")
        {
            InitializeComponent();
            MaNguoiDung = maND;
            VaiTro = vaiTro;

            this.Load -= FormMainAdmin_Load;
            this.Load += FormMainAdmin_Load;

            // Tự động gắn sự kiện Click cho nút "Quản lý Hệ thống" dù nút đó tên là gì trong Designer
            GanSuKienMenuTrai(this);
        }

        private bool LaAdmin()
        {
            string role = (VaiTro ?? "").Trim();
            return role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                || role.Equals("AD", StringComparison.OrdinalIgnoreCase)
                || role.Equals("Quản trị viên", StringComparison.OrdinalIgnoreCase);
        }

        private void GanSuKienMenuTrai(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn.Text.Contains("Hệ thống", StringComparison.OrdinalIgnoreCase))
                    {
                        btn.Click -= btnQuanLyHeThong_Click;
                        btn.Click += btnQuanLyHeThong_Click;
                    }
                }
                if (ctrl.HasChildren)
                {
                    GanSuKienMenuTrai(ctrl);
                }
            }
        }

        private void FormMainAdmin_Load(object sender, EventArgs e)
        {
            bool laAdmin = LaAdmin();

            // Chỉ Admin mới được vào Quản lý Nhân sự và Báo cáo Điểm thi
            if (btnQuanLyNhanSu != null)
            {
                btnQuanLyNhanSu.Enabled = laAdmin;
            }

            if (btnBaoCaoThongKe != null)
            {
                btnBaoCaoThongKe.Enabled = laAdmin;
                // Nếu muốn ẩn hẳn nút khi là GV thì bỏ comment dòng dưới:
                // btnBaoCaoThongKe.Visible = laAdmin;
            }

            // Nếu là Giáo viên: mở sẵn trang Quản lý Hệ thống
            if (!laAdmin)
            {
                MoFormCon(new FormGiaoVien(MaNguoiDung, VaiTro));
            }
        }

        private void MoFormCon(Form formCon)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }

            pnMainDesktop.Controls.Clear();
            activeForm = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            pnMainDesktop.Controls.Add(formCon);
            pnMainDesktop.Tag = formCon;
            formCon.BringToFront();
            formCon.Show();
        }

        private void btnQuanLyNhanSu_Click(object sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Chức năng Quản lý Nhân sự chỉ dành cho Admin!", "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new FormAdmin());
        }

        private void btnQuanLyHeThong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FormGiaoVien(MaNguoiDung, VaiTro));
        }

        private void btnBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Chức năng Báo cáo Điểm thi chỉ dành cho Admin!", "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MoFormCon(new FormBaoCaoThongKe());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}