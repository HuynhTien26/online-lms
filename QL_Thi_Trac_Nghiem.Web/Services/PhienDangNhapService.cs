namespace QL_Thi_Trac_Nghiem.Web.Services
{
    public class PhienDangNhapService
    {
        public event Action? OnChange;

        public string MaNguoiDung { get; private set; } = string.Empty;
        public string LoaiTaiKhoan { get; private set; } = string.Empty;
        public string VaiTroHienThi { get; private set; } = string.Empty;

        public bool DaDangNhap => !string.IsNullOrWhiteSpace(MaNguoiDung);
        public bool LaAdmin => LoaiTaiKhoan.Equals("AD", StringComparison.OrdinalIgnoreCase);
        public bool LaGiaoVien => LoaiTaiKhoan.Equals("GV", StringComparison.OrdinalIgnoreCase);
        public bool LaSinhVien => LoaiTaiKhoan.Equals("SV", StringComparison.OrdinalIgnoreCase) ||
                                LoaiTaiKhoan.Equals("TS", StringComparison.OrdinalIgnoreCase);

        public void DangNhapThanhCong(string maNguoiDung, string loaiTaiKhoan)
        {
            MaNguoiDung = maNguoiDung.Trim();
            LoaiTaiKhoan = loaiTaiKhoan.Trim().ToUpper();
            VaiTroHienThi = LoaiTaiKhoan switch
            {
                "AD" => "Quản trị viên",
                "GV" => "Giáo viên",
                "SV" or "TS" => "Sinh viên",
                _ => "Người dùng"
            };
            OnChange?.Invoke();
        }

        public void DangXuat()
        {
            MaNguoiDung = string.Empty;
            LoaiTaiKhoan = string.Empty;
            VaiTroHienThi = string.Empty;
            foreach (string ve in veCuaPhien.Values) dsVe.TryRemove(ve, out _);   // đăng xuất: thu hồi vé đã cấp
            veCuaPhien.Clear();
            OnChange?.Invoke();
        }

        // ================= LINK MỞ TÀI LIỆU (có kiểm tra quyền) =================
        // Phiên đăng nhập chỉ tồn tại trong kết nối Blazor, nên request tải file (HTTP thường) không biết ai đang xem.
        // Vì vậy khi trang hiển thị nút "Mở", ta kiểm tra quyền tại đây rồi cấp một "vé" ngẫu nhiên, ngắn hạn
        // gắn với đúng tài liệu đó. Endpoint /tai-lieu/file/{id} chỉ trả file khi vé hợp lệ.
        //  - Admin: mọi tài liệu.  - GV: tài liệu của mình hoặc đã duyệt.  - SV: chỉ tài liệu đã duyệt.
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int maTL, DateTime hetHan)> dsVe = new();
        private static readonly TimeSpan ThoiHanVe = TimeSpan.FromHours(2);
        private readonly Dictionary<int, string> veCuaPhien = new();

        public bool DuocXemTaiLieu(QL_Thi_Trac_Nghiem.DTO.TaiLieuDTO tl)
        {
            if (!DaDangNhap || tl == null) return false;
            if (LaAdmin) return true;
            if (tl.TrangThai == QL_Thi_Trac_Nghiem.BUS.MonBUS.DaDuyet) return true;
            return LaGiaoVien && string.Equals(tl.MaGV.Trim(), MaNguoiDung, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Link để mở tài liệu: link video ngoài giữ nguyên; file nội bộ kèm vé tạm. Không có quyền → "#".</summary>
        public string LinkTaiLieu(QL_Thi_Trac_Nghiem.DTO.TaiLieuDTO tl)
        {
            if (!DuocXemTaiLieu(tl)) return "#";
            if (tl.LaLink) return tl.DuongDan;

            DateTime now = DateTime.UtcNow;
            // Trang render lại nhiều lần: dùng lại vé của phiên này nếu còn hạn ít nhất 10 phút
            if (veCuaPhien.TryGetValue(tl.MaTL, out string? veCu)
                && dsVe.TryGetValue(veCu, out var v) && v.hetHan > now.AddMinutes(10))
                return $"/tai-lieu/file/{tl.MaTL}?ve={veCu}";

            foreach (var kv in dsVe)                       // dọn vé hết hạn
                if (kv.Value.hetHan < now) dsVe.TryRemove(kv.Key, out _);

            string ve = Guid.NewGuid().ToString("N");
            dsVe[ve] = (tl.MaTL, now.Add(ThoiHanVe));
            veCuaPhien[tl.MaTL] = ve;
            return $"/tai-lieu/file/{tl.MaTL}?ve={ve}";
        }

        public static bool KiemTraVe(int maTL, string? ve)
            => !string.IsNullOrEmpty(ve)
               && dsVe.TryGetValue(ve, out var v)
               && v.maTL == maTL
               && v.hetHan >= DateTime.UtcNow;
    }
}
