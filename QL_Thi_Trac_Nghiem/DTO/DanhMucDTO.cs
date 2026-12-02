using System;

namespace QL_Thi_Trac_Nghiem.DTO
{
    // 1. DTO Khoa
    public class KhoaDTO
    {
        public string MaKhoa { get; set; } = string.Empty;
        public string TenKhoa { get; set; } = string.Empty;
    }

    // 2. DTO Lớp học
    public class LopDTO
    {
        public string MaLop { get; set; } = string.Empty;
        public string TenLop { get; set; } = string.Empty;
        public string MaKhoa { get; set; } = string.Empty;
        public string TenKhoa { get; set; } = string.Empty;
    }

    // 3. DTO Môn học
    public class MonDTO
    {
        public string MaMon { get; set; } = string.Empty;
        public string TenMon { get; set; } = string.Empty;
        public int TinChi { get; set; }
        public string MaKhoa { get; set; } = string.Empty;
    }

    // 4. DTO Thống kê theo Quý Q1, Q2, Q3, Q4, Tổng cộng (Đáp ứng Mục 10 - Tuần 7 của cô)
    public class ThongKeTheoQuyDTO
    {
        public string MaDoiTuong { get; set; } = string.Empty;
        public string TenDoiTuong { get; set; } = string.Empty;
        public int Q1 { get; set; }
        public int Q2 { get; set; }
        public int Q3 { get; set; }
        public int Q4 { get; set; }
        public int TC => Q1 + Q2 + Q3 + Q4; // Cột Tổng cộng tự động tính (Field không nhập)
    }

    /// <summary>Tài liệu hướng dẫn (PDF / Video) do giảng viên đăng tải, Admin duyệt.</summary>
    public class TaiLieuDTO
    {
        public int MaTL { get; set; }
        public string TenTL { get; set; } = "";
        public string MaMon { get; set; } = "";
        public string TenMon { get; set; } = "";
        public string NamHoc { get; set; } = "";
        public string HocKy { get; set; } = "";
        public string Loai { get; set; } = "";          // PDF | Video
        public string DuongDan { get; set; } = "";      // tên file đã lưu hoặc link http(s)
        public string MaGV { get; set; } = "";
        public string TrangThai { get; set; } = "";
        public DateTime NgayTai { get; set; }

        public bool LaLink => DuongDan.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                           || DuongDan.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }
}