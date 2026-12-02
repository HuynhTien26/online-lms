using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using QL_Thi_Trac_Nghiem.DAO;
using QL_Thi_Trac_Nghiem.DTO;

namespace QL_Thi_Trac_Nghiem.BUS
{
    public class MonBUS
    {
        private const int MaMonToiDa = 20;
        private const int TenMonToiDa = 100;
        private const int MaKhoaToiDa = 20;

        private readonly MonDAO monDAO = new MonDAO();

        // Bộ nhớ đệm ArrayList phục vụ yêu cầu tìm kiếm trên ArrayList trong tầng BUS
        public static ArrayList arrMon = new ArrayList();

        // ================= ĐỌC DỮ LIỆU =================
        public List<MonDTO> DocDSMon()
        {
            try
            {
                List<MonDTO> list = monDAO.GetAllMon();
                arrMon = new ArrayList(list); // Đồng bộ vào bộ nhớ đệm
                return list;
            }
            catch (Exception)
            {
                return new List<MonDTO>(); // Mất kết nối khi đọc thì trả danh sách rỗng
            }
        }

        // ================= KIỂM TRA TRÙNG MÃ =================
        public bool KiemTraTrungMaMon(string maMon)
        {
            if (string.IsNullOrWhiteSpace(maMon)) return false;

            try
            {
                return monDAO.KiemTraTrungMaMon(maMon.Trim());
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ================= NGHIỆP VỤ THÊM =================
        public bool ThemMon(MonDTO m, out string thongBao)
        {
            if (!ChuanHoaVaKiemTra(m, out thongBao)) return false;

            try
            {
                if (monDAO.KiemTraTrungMaMon(m.MaMon))
                {
                    thongBao = $"Mã môn '{m.MaMon}' đã tồn tại trong hệ thống!";
                    return false;
                }

                bool kq = monDAO.InsertMon(m);
                thongBao = kq ? "Thêm môn học thành công!" : "Lỗi hệ thống khi thêm môn học!";
                if (kq) arrMon.Clear();
                return kq;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                thongBao = "Mã khoa không tồn tại. Vui lòng chọn lại khoa!";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 8152 || ex.Number == 2628)
            {
                thongBao = "Dữ liệu nhập vào vượt quá độ dài cho phép của CSDL!";
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối hoặc thực thi CSDL: " + ex.Message;
                return false;
            }
        }

        // ================= NGHIỆP VỤ CẬP NHẬT =================
        public bool CapNhatMon(MonDTO m, out string thongBao)
        {
            if (!ChuanHoaVaKiemTra(m, out thongBao)) return false;

            try
            {
                bool kq = monDAO.UpdateMon(m);
                thongBao = kq ? "Cập nhật môn học thành công!" : "Không tìm thấy mã môn để cập nhật!";
                if (kq) arrMon.Clear();
                return kq;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                thongBao = "Mã khoa không tồn tại. Vui lòng chọn lại khoa!";
                return false;
            }
            catch (SqlException ex) when (ex.Number == 8152 || ex.Number == 2628)
            {
                thongBao = "Dữ liệu nhập vào vượt quá độ dài cho phép của CSDL!";
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối hoặc thực thi CSDL: " + ex.Message;
                return false;
            }
        }

        // ================= NGHIỆP VỤ XÓA =================
        public bool XoaMon(string maMon, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maMon))
            {
                thongBao = "Vui lòng chọn môn học cần xóa!";
                return false;
            }

            maMon = maMon.Trim();

            try
            {
                if (monDAO.DemThamChieuMon(maMon) > 0)
                {
                    thongBao = "Môn học đang được sử dụng, không thể xóa!";
                    return false;
                }

                bool kq = monDAO.DeleteMon(maMon);
                thongBao = kq ? "Xóa môn học thành công!" : "Không tìm thấy mã môn để xóa!";
                if (kq) arrMon.Clear();
                return kq;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // Lưới an toàn nếu CSDL có FK chặn xóa
                thongBao = "Môn học đang được sử dụng, không thể xóa!";
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối hoặc thực thi CSDL: " + ex.Message;
                return false;
            }
        }

        // ================= TÌM KIẾM TRÊN ARRAYLIST =================
        public List<MonDTO> TimKiemMon(string tuKhoa)
        {
            if (arrMon == null || arrMon.Count == 0) DocDSMon();

            List<MonDTO> ketQua = new List<MonDTO>();
            tuKhoa = (tuKhoa ?? "").Trim().ToLower();

            foreach (object item in arrMon!)
            {
                if (item is MonDTO m)
                {
                    if (m.MaMon.ToLower().Contains(tuKhoa) || m.TenMon.ToLower().Contains(tuKhoa))
                    {
                        ketQua.Add(m);
                    }
                }
            }
            return ketQua;
        }

        // ================= KIỂM TRA DỮ LIỆU ĐẦU VÀO =================
        private bool ChuanHoaVaKiemTra(MonDTO m, out string thongBao)
        {
            if (m == null)
            {
                thongBao = "Dữ liệu môn học không hợp lệ!";
                return false;
            }

            m.MaMon = (m.MaMon ?? "").Trim();
            m.TenMon = (m.TenMon ?? "").Trim();
            m.MaKhoa = (m.MaKhoa ?? "").Trim();

            if (string.IsNullOrWhiteSpace(m.MaMon) || string.IsNullOrWhiteSpace(m.TenMon))
            {
                thongBao = "Mã môn và Tên môn không được để trống!";
                return false;
            }

            if (m.MaMon.Length > MaMonToiDa)
            {
                thongBao = $"Mã môn không được vượt quá {MaMonToiDa} ký tự!";
                return false;
            }

            if (m.MaMon.Contains(" "))
            {
                thongBao = "Mã môn không được chứa khoảng trắng!";
                return false;
            }

            if (m.TenMon.Length > TenMonToiDa)
            {
                thongBao = $"Tên môn không được vượt quá {TenMonToiDa} ký tự!";
                return false;
            }

            if (m.TinChi <= 0 || m.TinChi > 15)
            {
                thongBao = "Số tín chỉ phải lớn hơn 0 và không vượt quá 15!";
                return false;
            }

            if (m.MaKhoa.Length > MaKhoaToiDa)
            {
                thongBao = $"Mã khoa không được vượt quá {MaKhoaToiDa} ký tự!";
                return false;
            }

            if (!string.IsNullOrEmpty(m.MaKhoa))
            {
                try
                {
                    if (!monDAO.KiemTraTonTaiKhoa(m.MaKhoa))
                    {
                        thongBao = $"Mã khoa '{m.MaKhoa}' không tồn tại trong hệ thống!";
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    thongBao = "Lỗi kết nối hoặc thực thi CSDL: " + ex.Message;
                    return false;
                }
            }

            thongBao = "";
            return true;
        }

        // ================= TÀI LIỆU HỌC TẬP =================
        public const string LoaiPDF = "PDF";
        public const string LoaiVideo = "Video";
        public const string ChoDuyet = "Chờ duyệt";
        public const string DaDuyet = "Đã duyệt";
        public const string TuChoi = "Từ chối";

        private static readonly string[] DuoiVideo = { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".webm", ".m4v" };

        /// <summary>Dung lượng tối đa của 1 file tài liệu (dùng chung WinForms + Web). File được lưu thẳng vào CSDL.</summary>
        public const long KichThuocToiDa = 200L * 1024 * 1024; // 200 MB

        private static (bool ok, string msg) KiemTraKichThuoc(long soByte)
            => soByte > KichThuocToiDa
                ? (false, $"File quá lớn ({soByte / 1024.0 / 1024:0.#} MB). Dung lượng tối đa là {KichThuocToiDa / 1024 / 1024} MB.")
                : (true, "");

        /// <summary>
        /// Thư mục ĐỆM trên máy (WinForms + Web dùng chung). Nội dung gốc của tài liệu nằm trong CSDL (Tai_Lieu.Noi_Dung);
        /// file chỉ được ghi ra đây khi cần mở/xem, xóa thư mục này đi app sẽ tự lấy lại từ CSDL.
        /// </summary>
        public static string ThuMucTaiLieu
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "QL_Thi_Trac_Nghiem", "TaiLieu");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        /// <summary>
        /// Đường dẫn file để mở tài liệu (null nếu là link hoặc CSDL không có nội dung).
        /// Nếu file chưa có trong thư mục đệm thì lấy nội dung từ CSDL ghi ra.
        /// </summary>
        public static string? LayDuongDanFile(TaiLieuDTO tl)
        {
            if (tl == null || tl.LaLink || string.IsNullOrWhiteSpace(tl.DuongDan)) return null;
            string path = Path.Combine(ThuMucTaiLieu, Path.GetFileName(tl.DuongDan));
            if (File.Exists(path)) return path;

            byte[]? noiDung = new MonDAO().LayNoiDungTaiLieu(tl.MaTL);
            if (noiDung == null || noiDung.Length == 0) return null;
            string tam = path + "." + Guid.NewGuid().ToString("N") + ".tmp";   // ghi file tạm rồi đổi tên: tránh 2 request ghi cùng lúc
            File.WriteAllBytes(tam, noiDung);
            try { File.Move(tam, path); } catch (IOException) { File.Delete(tam); }
            return path;
        }

        public static string LayContentType(TaiLieuDTO tl)
        {
            string ext = Path.GetExtension(tl.DuongDan).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".mp4" or ".m4v" => "video/mp4",
                ".webm" => "video/webm",
                ".mov" => "video/quicktime",
                ".avi" => "video/x-msvideo",
                ".wmv" => "video/x-ms-wmv",
                ".mkv" => "video/x-matroska",
                _ => "application/octet-stream"
            };
        }

        public List<TaiLieuDTO> LayTaiLieuCuaGV(string maGV, string trangThai = "Tất cả")
            => monDAO.LayDanhSachTaiLieu(maGV ?? "", trangThai);

        public List<TaiLieuDTO> LayTatCaTaiLieu(string trangThai = "Tất cả")
            => monDAO.LayDanhSachTaiLieu("", trangThai);

        /// <summary>Tài liệu SV được xem: chỉ những tài liệu đã được Admin duyệt.</summary>
        public List<TaiLieuDTO> LayTaiLieuChoSV(string tenMon, string namHoc, string hocKy)
            => monDAO.LayDanhSachTaiLieu("", DaDuyet, tenMon, namHoc, hocKy);

        public TaiLieuDTO? LayTaiLieu(int maTL) => monDAO.LayTaiLieu(maTL);

        private static (bool ok, string msg) KiemTraThongTin(string ten, string maMon, string namHoc, string hocKy, string loai)
        {
            if (string.IsNullOrWhiteSpace(ten)) return (false, "Vui lòng nhập tên tài liệu!");
            if (string.IsNullOrWhiteSpace(maMon)) return (false, "Vui lòng chọn môn học!");
            if (string.IsNullOrWhiteSpace(namHoc) || namHoc == "Tất cả") return (false, "Vui lòng chọn năm học!");
            if (string.IsNullOrWhiteSpace(hocKy) || hocKy == "Tất cả") return (false, "Vui lòng chọn học kỳ!");
            if (loai != LoaiPDF && loai != LoaiVideo) return (false, "Loại tài liệu phải là PDF hoặc Video!");
            return (true, "");
        }

        private static (bool ok, string msg) KiemTraDuoiFile(string tenFile, string loai)
        {
            string ext = Path.GetExtension(tenFile ?? "").ToLowerInvariant();
            if (loai == LoaiPDF && ext != ".pdf")
                return (false, "Tài liệu loại PDF phải là file .pdf!");
            if (loai == LoaiVideo && !DuoiVideo.Contains(ext))
                return (false, "Video hướng dẫn phải là file " + string.Join(", ", DuoiVideo) + " hoặc một link http(s)!");
            return (true, "");
        }

        private static string TaoTenFileLuu(string tenGoc)
        {
            string ext = Path.GetExtension(tenGoc).ToLowerInvariant();
            return $"TL_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}".Substring(0, 36) + ext;
        }

        /// <summary>
        /// GV đăng tải tài liệu (WinForms + Web). nguon = đường dẫn file trên máy (nội dung file được lưu vào CSDL)
        /// hoặc link http(s) (chỉ áp dụng cho video).
        /// </summary>
        public (bool ok, string msg) DangTaiTaiLieu(string ten, string maMon, string namHoc, string hocKy, string loai, string nguon, string maGV)
        {
            var kt = KiemTraThongTin(ten, maMon, namHoc, hocKy, loai);
            if (!kt.ok) return kt;

            nguon = (nguon ?? "").Trim();
            if (nguon == "") return (false, "Vui lòng chọn file tài liệu" + (loai == LoaiVideo ? " hoặc nhập link video!" : "!"));

            bool laLink = nguon.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                       || nguon.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            string duongDanLuu;
            byte[]? noiDung = null;

            if (laLink)
            {
                if (loai != LoaiVideo) return (false, "Tài liệu PDF phải chọn file .pdf từ máy, không dùng link.");
                duongDanLuu = nguon;
            }
            else
            {
                if (!File.Exists(nguon)) return (false, "Không tìm thấy file đã chọn!");
                var kk = KiemTraKichThuoc(new FileInfo(nguon).Length);
                if (!kk.ok) return kk;
                var kf = KiemTraDuoiFile(nguon, loai);
                if (!kf.ok) return kf;

                duongDanLuu = TaoTenFileLuu(nguon);   // tên file (giữ đuôi để biết loại nội dung khi mở)
                noiDung = File.ReadAllBytes(nguon);    // nội dung lưu vào CSDL
            }

            return Luu(ten, maMon, namHoc, hocKy, loai, duongDanLuu, maGV, noiDung);
        }

        /// <summary>Kiểm tra trước khi Web nhận file upload (tránh tải cả file rồi mới báo sai định dạng).</summary>
        public static (bool ok, string msg) KiemTraTruocKhiTai(string ten, string maMon, string namHoc, string hocKy, string loai, string tenFileGoc, long kichThuoc = 0)
        {
            var kt = KiemTraThongTin(ten, maMon, namHoc, hocKy, loai);
            if (!kt.ok) return kt;
            var kk = KiemTraKichThuoc(kichThuoc);
            return kk.ok ? KiemTraDuoiFile(tenFileGoc, loai) : kk;
        }

        private (bool ok, string msg) Luu(string ten, string maMon, string namHoc, string hocKy, string loai, string duongDan, string maGV, byte[]? noiDung)
        {
            monDAO.ThemTaiLieu(new TaiLieuDTO
            {
                TenTL = ten.Trim(),
                MaMon = maMon.Trim(),
                NamHoc = namHoc.Trim(),
                HocKy = hocKy.Trim(),
                Loai = loai,
                DuongDan = duongDan,
                MaGV = maGV ?? ""
            }, noiDung);
            return (true, "Đã đăng tải tài liệu. Tài liệu đang ở trạng thái 'Chờ duyệt' — sinh viên sẽ thấy sau khi Admin duyệt.");
        }

        public (bool ok, string msg) DuyetTaiLieu(int maTL, bool laAdmin, bool chapNhan)
        {
            if (!laAdmin) return (false, "Chỉ Admin mới có quyền duyệt tài liệu!");
            var tl = monDAO.LayTaiLieu(maTL);
            if (tl == null) return (false, "Không tìm thấy tài liệu.");
            string moi = chapNhan ? DaDuyet : TuChoi;
            if (tl.TrangThai == moi) return (false, $"Tài liệu đã ở trạng thái '{moi}'.");
            bool ok = monDAO.CapNhatTrangThai(maTL, moi);
            return (ok, ok ? (chapNhan ? "Đã duyệt tài liệu — sinh viên có thể xem." : "Đã từ chối tài liệu.") : "Cập nhật thất bại.");
        }

        /// <summary>Admin xóa mọi tài liệu; GV chỉ xóa tài liệu của mình khi chưa được duyệt.</summary>
        public (bool ok, string msg) XoaTaiLieu(int maTL, string maNguoiDung, bool laAdmin)
        {
            var tl = monDAO.LayTaiLieu(maTL);
            if (tl == null) return (false, "Không tìm thấy tài liệu.");
            if (!laAdmin)
            {
                if (!string.Equals(tl.MaGV.Trim(), (maNguoiDung ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                    return (false, "Bạn chỉ được xóa tài liệu do mình đăng tải.");
                if (tl.TrangThai == DaDuyet)
                    return (false, "Tài liệu đã được duyệt, chỉ Admin mới được xóa.");
            }

            bool ok = monDAO.XoaTaiLieu(maTL);   // xóa dòng trong CSDL = xóa luôn nội dung file
            if (ok && !tl.LaLink && !string.IsNullOrWhiteSpace(tl.DuongDan))
            {
                // dọn bản đệm trên máy (nếu có)
                try { File.Delete(Path.Combine(ThuMucTaiLieu, Path.GetFileName(tl.DuongDan))); } catch { /* file đang mở: bỏ qua */ }
            }
            return (ok, ok ? "Đã xóa tài liệu." : "Xóa tài liệu thất bại.");
        }
    }
}
