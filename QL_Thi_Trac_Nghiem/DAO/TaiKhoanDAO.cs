using System;
using System.Data;
using System.Data.SqlClient;

namespace QL_Thi_Trac_Nghiem.DAO
{
    public class TaiKhoanDAO
    {
        private static TaiKhoanDAO? instance;
        public static TaiKhoanDAO Instance => instance ??= new TaiKhoanDAO();
        private TaiKhoanDAO() { }

        public string KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            const string sql = @"
                SELECT LoaiTaiKhoan
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";

            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = (tenDangNhap ?? "").Trim();
                cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 50).Value = (matKhau ?? "").Trim();

                conn.Open();
                object? res = cmd.ExecuteScalar();
                return res == null || res == DBNull.Value ? string.Empty : res.ToString()?.Trim() ?? string.Empty;
            }
        }

        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, out string thongBao)
        {
            thongBao = "";
            string user = (tenDangNhap ?? "").Trim();
            string oldPass = (matKhauCu ?? "").Trim();
            string newPass = (matKhauMoi ?? "").Trim();

            using (SqlConnection conn = MyConnection.GetConnection())
            {
                conn.Open();

                const string checkSql = @"
                    SELECT COUNT(1)
                    FROM TaiKhoan
                    WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = user;
                    checkCmd.Parameters.Add("@MatKhauCu", SqlDbType.NVarChar, 256).Value = oldPass;

                    int hopLe = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (hopLe == 0)
                    {
                        thongBao = "Mật khẩu hiện tại không chính xác!";
                        return false;
                    }
                }

                const string updateSql = @"
                    UPDATE TaiKhoan
                    SET MatKhau = @MatKhauMoi,
                        PhaiDoiMatKhau = CASE WHEN COL_LENGTH('TaiKhoan', 'PhaiDoiMatKhau') IS NOT NULL THEN 0 ELSE PhaiDoiMatKhau END,
                        NgayCapNhatMatKhau = CASE WHEN COL_LENGTH('TaiKhoan', 'NgayCapNhatMatKhau') IS NOT NULL THEN GETDATE() ELSE NgayCapNhatMatKhau END
                    WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu";

                // Dùng câu lệnh tương thích mọi phiên bản cột của bảng TaiKhoan
                const string safeUpdateSql = @"
                    DECLARE @sql NVARCHAR(MAX) = N'UPDATE TaiKhoan SET MatKhau = @MatKhauMoi';
                    IF COL_LENGTH('TaiKhoan', 'PhaiDoiMatKhau') IS NOT NULL
                        SET @sql = @sql + N', PhaiDoiMatKhau = 0';
                    IF COL_LENGTH('TaiKhoan', 'NgayCapNhatMatKhau') IS NOT NULL
                        SET @sql = @sql + N', NgayCapNhatMatKhau = GETDATE()';
                    SET @sql = @sql + N' WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu';
                    EXEC sp_executesql @sql,
                        N'@TenDangNhap VARCHAR(50), @MatKhauCu NVARCHAR(256), @MatKhauMoi NVARCHAR(256)',
                        @TenDangNhap = @TenDangNhap, @MatKhauCu = @MatKhauCu, @MatKhauMoi = @MatKhauMoi;";

                using (SqlCommand updateCmd = new SqlCommand(safeUpdateSql, conn))
                {
                    updateCmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = user;
                    updateCmd.Parameters.Add("@MatKhauCu", SqlDbType.NVarChar, 256).Value = oldPass;
                    updateCmd.Parameters.Add("@MatKhauMoi", SqlDbType.NVarChar, 256).Value = newPass;

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        thongBao = "Đổi mật khẩu thành công! Lần đăng nhập sau hãy dùng mật khẩu mới.";
                        return true;
                    }
                }
            }

            thongBao = "Không thể cập nhật mật khẩu. Vui lòng thử lại!";
            return false;
        }
    }
}