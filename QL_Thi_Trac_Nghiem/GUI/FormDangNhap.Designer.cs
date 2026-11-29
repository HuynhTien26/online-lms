namespace QL_Thi_Trac_Nghiem.GUI
{
    partial class FormDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new System.Windows.Forms.Label();
            txtTaiKhoan = new System.Windows.Forms.TextBox();
            txtMatKhau = new System.Windows.Forms.TextBox();
            btnDangNhap = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            pnlDoiMatKhau = new System.Windows.Forms.Panel();
            txtMatKhauHienTai = new System.Windows.Forms.TextBox();
            txtTaiKhoanDoiMK = new System.Windows.Forms.TextBox();
            btnDoiMatKhau = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            txtMatKhauMoi = new System.Windows.Forms.TextBox();
            txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            btnXacNhanDoiMK = new System.Windows.Forms.Button();
            btnHuyDoiMK = new System.Windows.Forms.Button();
            label8 = new System.Windows.Forms.Label();
            pnlDoiMatKhau.SuspendLayout();
            SuspendLayout();
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(330, 67);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "ĐĂNG NHẬP";
            //
            // txtTaiKhoan
            //
            txtTaiKhoan.Location = new System.Drawing.Point(330, 117);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new System.Drawing.Size(217, 23);
            txtTaiKhoan.TabIndex = 1;
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new System.Drawing.Point(330, 172);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new System.Drawing.Size(217, 23);
            txtMatKhau.TabIndex = 2;
            //
            // btnDangNhap
            //
            btnDangNhap.Location = new System.Drawing.Point(330, 235);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new System.Drawing.Size(85, 25);
            btnDangNhap.TabIndex = 3;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(263, 120);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(61, 15);
            label2.TabIndex = 4;
            label2.Text = "Tài khoản:";
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(263, 175);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(60, 15);
            label3.TabIndex = 5;
            label3.Text = "Mật khẩu:";
            //
            // pnlDoiMatKhau
            //
            pnlDoiMatKhau.Controls.Add(label8);
            pnlDoiMatKhau.Controls.Add(btnHuyDoiMK);
            pnlDoiMatKhau.Controls.Add(btnXacNhanDoiMK);
            pnlDoiMatKhau.Controls.Add(txtXacNhanMatKhau);
            pnlDoiMatKhau.Controls.Add(txtMatKhauMoi);
            pnlDoiMatKhau.Controls.Add(label7);
            pnlDoiMatKhau.Controls.Add(label6);
            pnlDoiMatKhau.Controls.Add(label5);
            pnlDoiMatKhau.Controls.Add(label4);
            pnlDoiMatKhau.Controls.Add(txtMatKhauHienTai);
            pnlDoiMatKhau.Controls.Add(txtTaiKhoanDoiMK);
            pnlDoiMatKhau.Location = new System.Drawing.Point(571, 39);
            pnlDoiMatKhau.Name = "pnlDoiMatKhau";
            pnlDoiMatKhau.Size = new System.Drawing.Size(492, 381);
            pnlDoiMatKhau.TabIndex = 6;
            pnlDoiMatKhau.Visible = false;
            //
            // txtMatKhauHienTai
            //
            txtMatKhauHienTai.Location = new System.Drawing.Point(156, 133);
            txtMatKhauHienTai.Name = "txtMatKhauHienTai";
            txtMatKhauHienTai.PasswordChar = '*';
            txtMatKhauHienTai.Size = new System.Drawing.Size(223, 23);
            txtMatKhauHienTai.TabIndex = 1;
            //
            // txtTaiKhoanDoiMK
            //
            txtTaiKhoanDoiMK.Location = new System.Drawing.Point(156, 78);
            txtTaiKhoanDoiMK.Name = "txtTaiKhoanDoiMK";
            txtTaiKhoanDoiMK.Size = new System.Drawing.Size(223, 23);
            txtTaiKhoanDoiMK.TabIndex = 0;
            //
            // btnDoiMatKhau
            //
            btnDoiMatKhau.Location = new System.Drawing.Point(445, 235);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new System.Drawing.Size(102, 25);
            btnDoiMatKhau.TabIndex = 7;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = true;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(16, 81);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(61, 15);
            label4.TabIndex = 2;
            label4.Text = "Tài khoản:";
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(16, 136);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(134, 15);
            label5.TabIndex = 3;
            label5.Text = "Nhập mật khẩu hiện tại:";
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(16, 200);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(116, 15);
            label6.TabIndex = 4;
            label6.Text = "Nhập mật khẩu mới:";
            //
            // label7
            //
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(16, 236);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(131, 15);
            label7.TabIndex = 5;
            label7.Text = "Nhập lại mật khẩu mới:";
            //
            // txtMatKhauMoi
            //
            txtMatKhauMoi.Location = new System.Drawing.Point(156, 196);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PasswordChar = '*';
            txtMatKhauMoi.Size = new System.Drawing.Size(223, 23);
            txtMatKhauMoi.TabIndex = 6;
            //
            // txtXacNhanMatKhau
            //
            txtXacNhanMatKhau.Location = new System.Drawing.Point(156, 233);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.PasswordChar = '*';
            txtXacNhanMatKhau.Size = new System.Drawing.Size(223, 23);
            txtXacNhanMatKhau.TabIndex = 7;
            //
            // btnXacNhanDoiMK
            //
            btnXacNhanDoiMK.Location = new System.Drawing.Point(156, 289);
            btnXacNhanDoiMK.Name = "btnXacNhanDoiMK";
            btnXacNhanDoiMK.Size = new System.Drawing.Size(80, 25);
            btnXacNhanDoiMK.TabIndex = 8;
            btnXacNhanDoiMK.Text = "Xác nhận";
            btnXacNhanDoiMK.UseVisualStyleBackColor = true;
            btnXacNhanDoiMK.Click += btnXacNhanDoiMK_Click;
            //
            // btnHuyDoiMK
            //
            btnHuyDoiMK.Location = new System.Drawing.Point(244, 289);
            btnHuyDoiMK.Name = "btnHuyDoiMK";
            btnHuyDoiMK.Size = new System.Drawing.Size(75, 25);
            btnHuyDoiMK.TabIndex = 9;
            btnHuyDoiMK.Text = "Hủy";
            btnHuyDoiMK.UseVisualStyleBackColor = true;
            btnHuyDoiMK.Click += btnHuyDoiMK_Click;
            //
            // label8
            //
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(156, 28);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(91, 15);
            label8.TabIndex = 10;
            label8.Text = "ĐỔI MẬT KHẨU";
            //
            // FormDangNhap
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1075, 450);
            Controls.Add(btnDoiMatKhau);
            Controls.Add(pnlDoiMatKhau);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnDangNhap);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTaiKhoan);
            Controls.Add(label1);
            Name = "FormDangNhap";
            Text = "Đăng nhập hệ thống";
            pnlDoiMatKhau.ResumeLayout(false);
            pnlDoiMatKhau.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlDoiMatKhau;
        private System.Windows.Forms.TextBox txtMatKhauHienTai;
        private System.Windows.Forms.TextBox txtTaiKhoanDoiMK;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnHuyDoiMK;
        private System.Windows.Forms.Button btnXacNhanDoiMK;
        private System.Windows.Forms.Label label8;
    }
}