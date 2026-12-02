using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QL_Thi_Trac_Nghiem.DTO;

namespace QL_Thi_Trac_Nghiem.DAO
{
    public class MonDAO
    {
        // 1. Đọc danh sách Môn học (có Join với Khoa để lấy Tên Khoa nếu cần)
        public List<MonDTO> GetAllMon()
        {
            List<MonDTO> list = new List<MonDTO>();
            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "SELECT Ma_Mon, Ten_Mon, ISNULL(Tin_Chi, 3) AS Tin_Chi, ISNULL(Ma_Khoa, '') AS Ma_Khoa FROM Mon ORDER BY Ma_Mon";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new MonDTO
                        {
                            MaMon = rd["Ma_Mon"].ToString() ?? "",
                            TenMon = rd["Ten_Mon"].ToString() ?? "",
                            TinChi = Convert.ToInt32(rd["Tin_Chi"]),
                            MaKhoa = rd["Ma_Khoa"].ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }

        // 2. Kiểm tra trùng Mã môn
        public bool KiemTraTrungMaMon(string maMon)
        {
            if (string.IsNullOrWhiteSpace(maMon)) return false;

            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "SELECT COUNT(1) FROM Mon WHERE Ma_Mon = @Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maMon.Trim());
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Kiểm tra khoa có tồn tại để BUS chặn lỗi khóa ngoại trước khi thêm/sửa môn
        public bool KiemTraTonTaiKhoa(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa)) return false;

            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "SELECT COUNT(1) FROM Khoa WHERE Ma_Khoa = @Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maKhoa.Trim());
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // 3. Thêm Môn học mới
        public bool InsertMon(MonDTO m)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "INSERT INTO Mon (Ma_Mon, Ten_Mon, Tin_Chi, Ma_Khoa) VALUES (@Ma, @Ten, @TC, @MaKhoa)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", m.MaMon);
                cmd.Parameters.AddWithValue("@Ten", m.TenMon);
                cmd.Parameters.AddWithValue("@TC", m.TinChi);
                cmd.Parameters.AddWithValue("@MaKhoa", string.IsNullOrWhiteSpace(m.MaKhoa) ? DBNull.Value : m.MaKhoa);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 4. Cập nhật Môn học
        public bool UpdateMon(MonDTO m)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "UPDATE Mon SET Ten_Mon = @Ten, Tin_Chi = @TC, Ma_Khoa = @MaKhoa WHERE Ma_Mon = @Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", m.MaMon);
                cmd.Parameters.AddWithValue("@Ten", m.TenMon);
                cmd.Parameters.AddWithValue("@TC", m.TinChi);
                cmd.Parameters.AddWithValue("@MaKhoa", string.IsNullOrWhiteSpace(m.MaKhoa) ? DBNull.Value : m.MaKhoa);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Đếm tham chiếu tới môn để chặn xóa trước khi dữ liệu bị xóa dây chuyền
        public int DemThamChieuMon(string maMon)
        {
            if (string.IsNullOrWhiteSpace(maMon)) return 0;

            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = @"
                    SELECT (SELECT COUNT(1) FROM De_Thi     WHERE Ma_Mon = @Ma)
                         + (SELECT COUNT(1) FROM Giang_Vien WHERE Ma_Mon = @Ma)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maMon.Trim());
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // 5. Xóa Môn học
        public bool DeleteMon(string maMon)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            {
                string sql = "DELETE FROM Mon WHERE Ma_Mon = @Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", maMon);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ================= TÀI LIỆU HỌC TẬP =================

        private const string SelectTaiLieu = @"
                SELECT tl.Ma_TL, tl.Ten_TL, tl.Ma_Mon, ISNULL(m.Ten_Mon, tl.Ma_Mon) AS Ten_Mon,
                       tl.Nam_Hoc, tl.Hoc_Ky, tl.Loai, tl.Duong_Dan, ISNULL(tl.Ma_GV, '') AS Ma_GV,
                       tl.Trang_Thai, tl.Ngay_Tai
                FROM Tai_Lieu tl
                LEFT JOIN Mon m ON tl.Ma_Mon = m.Ma_Mon";

        /// <summary>
        /// maGV rỗng = tất cả GV; trangThai rỗng/"Tất cả" = mọi trạng thái; các bộ lọc môn/năm/HK rỗng hoặc "Tất cả" = bỏ qua.
        /// </summary>
        public List<TaiLieuDTO> LayDanhSachTaiLieu(string maGV, string trangThai, string tenMon = "", string namHoc = "", string hocKy = "")
        {
            string sql = SelectTaiLieu + @"
                WHERE (@MaGV = '' OR UPPER(LTRIM(RTRIM(tl.Ma_GV))) = UPPER(LTRIM(RTRIM(@MaGV))))
                  AND (@TrangThai = '' OR @TrangThai = N'Tất cả' OR tl.Trang_Thai = @TrangThai)
                  AND (@TenMon = '' OR @TenMon = N'Tất cả' OR m.Ten_Mon = @TenMon OR tl.Ma_Mon = @TenMon)
                  AND (@NamHoc = '' OR @NamHoc = N'Tất cả' OR tl.Nam_Hoc = @NamHoc)
                  AND (@HocKy = '' OR @HocKy = N'Tất cả' OR tl.Hoc_Ky = @HocKy)
                ORDER BY tl.Ngay_Tai DESC";

            var list = new List<TaiLieuDTO>();
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaGV", (maGV ?? "").Trim());
                cmd.Parameters.AddWithValue("@TrangThai", trangThai ?? "");
                cmd.Parameters.AddWithValue("@TenMon", tenMon ?? "");
                cmd.Parameters.AddWithValue("@NamHoc", namHoc ?? "");
                cmd.Parameters.AddWithValue("@HocKy", hocKy ?? "");
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        list.Add(DocTaiLieu(rd));
                }
            }
            return list;
        }

        public TaiLieuDTO? LayTaiLieu(int maTL)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(SelectTaiLieu + " WHERE tl.Ma_TL = @MaTL", conn))
            {
                cmd.Parameters.AddWithValue("@MaTL", maTL);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                    return rd.Read() ? DocTaiLieu(rd) : null;
            }
        }

        /// <summary>Thêm tài liệu. noiDung = nội dung file (lưu thẳng vào CSDL, cột Noi_Dung); null nếu là link video.</summary>
        public int ThemTaiLieu(TaiLieuDTO tl, byte[]? noiDung = null)
        {
            const string sql = @"
                INSERT INTO Tai_Lieu (Ten_TL, Ma_Mon, Nam_Hoc, Hoc_Ky, Loai, Duong_Dan, Ma_GV, Trang_Thai, Ngay_Tai, Noi_Dung)
                VALUES (@Ten, @MaMon, @NamHoc, @HocKy, @Loai, @DuongDan, @MaGV, N'Chờ duyệt', GETDATE(), @NoiDung);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandTimeout = 300; // file lớn
                cmd.Parameters.Add("@NoiDung", System.Data.SqlDbType.VarBinary, -1).Value = (object?)noiDung ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@Ten", tl.TenTL);
                cmd.Parameters.AddWithValue("@MaMon", tl.MaMon);
                cmd.Parameters.AddWithValue("@NamHoc", tl.NamHoc);
                cmd.Parameters.AddWithValue("@HocKy", tl.HocKy);
                cmd.Parameters.AddWithValue("@Loai", tl.Loai);
                cmd.Parameters.AddWithValue("@DuongDan", tl.DuongDan);
                cmd.Parameters.AddWithValue("@MaGV", string.IsNullOrWhiteSpace(tl.MaGV) ? DBNull.Value : tl.MaGV.Trim());
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool CapNhatTrangThai(int maTL, string trangThai)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("UPDATE Tai_Lieu SET Trang_Thai = @TT WHERE Ma_TL = @MaTL", conn))
            {
                cmd.Parameters.AddWithValue("@TT", trangThai);
                cmd.Parameters.AddWithValue("@MaTL", maTL);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Nội dung file của tài liệu (cột Noi_Dung). Null nếu tài liệu là link hoặc chưa có nội dung.</summary>
        public byte[]? LayNoiDungTaiLieu(int maTL)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT Noi_Dung FROM Tai_Lieu WHERE Ma_TL = @MaTL", conn))
            {
                cmd.CommandTimeout = 300;
                cmd.Parameters.AddWithValue("@MaTL", maTL);
                conn.Open();
                object? v = cmd.ExecuteScalar();
                return v == null || v == DBNull.Value ? null : (byte[])v;
            }
        }

        public bool XoaTaiLieu(int maTL)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Tai_Lieu WHERE Ma_TL = @MaTL", conn))
            {
                cmd.Parameters.AddWithValue("@MaTL", maTL);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static TaiLieuDTO DocTaiLieu(SqlDataReader rd) => new TaiLieuDTO
        {
            MaTL = Convert.ToInt32(rd["Ma_TL"]),
            TenTL = rd["Ten_TL"].ToString() ?? "",
            MaMon = rd["Ma_Mon"].ToString() ?? "",
            TenMon = rd["Ten_Mon"].ToString() ?? "",
            NamHoc = rd["Nam_Hoc"].ToString() ?? "",
            HocKy = rd["Hoc_Ky"].ToString() ?? "",
            Loai = rd["Loai"].ToString() ?? "",
            DuongDan = rd["Duong_Dan"].ToString() ?? "",
            MaGV = rd["Ma_GV"].ToString() ?? "",
            TrangThai = rd["Trang_Thai"].ToString() ?? "",
            NgayTai = Convert.ToDateTime(rd["Ngay_Tai"])
        };
    }
}