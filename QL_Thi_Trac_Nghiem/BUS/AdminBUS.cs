using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using QL_Thi_Trac_Nghiem.DAO;
using QL_Thi_Trac_Nghiem.DTO;

namespace QL_Thi_Trac_Nghiem.BUS
{
    public class AdminBUS
    {
        public static List<GiangVienDTO>? dsgv;
        public static List<SinhVienDTO>? dssv;

        public static ArrayList arrKhoa = new ArrayList();
        public static ArrayList arrLop = new ArrayList();
        public static ArrayList arrMon = new ArrayList();

        private readonly AdminDAO dao = new AdminDAO();

        // ================= PHẦN QUẢN LÝ KHOA, MÔN, LỚP, KỲ THI ĐỘNG TỪ SQL =================
        public List<KhoaDTO> DocDSKhoa()
        {
            List<KhoaDTO> list = dao.GetAllKhoa();
            arrKhoa = new ArrayList(list);
            return list;
        }

        public List<LopDTO> DocDSLop()
        {
            List<LopDTO> list = dao.GetAllLop();
            arrLop = new ArrayList(list);
            return list;
        }

        public List<MonDTO> DocDSMon()
        {
            List<MonDTO> list = dao.GetAllMon();
            arrMon = new ArrayList(list);
            return list;
        }

        public List<string> DocDSHocKy() => dao.GetDanhSachHocKy();

        public List<string> DocDSNamHoc() => dao.GetDanhSachNamHoc();

        public List<LopDTO> TimKiemLopTrenArrayList(string tuKhoa, string maKhoaFilter = "")
        {
            if (arrLop == null || arrLop.Count == 0) DocDSLop();
            List<LopDTO> ketQua = new List<LopDTO>();
            tuKhoa = (tuKhoa ?? "").Trim().ToLower();

            foreach (object item in arrLop!)
            {
                if (item is LopDTO l)
                {
                    bool khopTuKhoa = string.IsNullOrEmpty(tuKhoa) ||
                                      l.MaLop.ToLower().Contains(tuKhoa) ||
                                      l.TenLop.ToLower().Contains(tuKhoa);
                    bool khopKhoa = string.IsNullOrEmpty(maKhoaFilter) ||
                                    l.MaKhoa.Equals(maKhoaFilter, StringComparison.OrdinalIgnoreCase);

                    if (khopTuKhoa && khopKhoa)
                        ketQua.Add(l);
                }
            }
            return ketQua;
        }

        public List<KhoaDTO> LayDanhSachKhoa() => dao.GetAllKhoa();
        public List<MonDTO> LayDanhSachMon() => dao.GetAllMon();
        public List<LopDTO> LayDanhSachLop() => dao.GetAllLop();

        

        // ================= PHẦN GIÁO VIÊN =================
        public List<GiangVienDTO> DocDSGV()
        {
            if (dsgv == null || dsgv.Count == 0) dsgv = dao.DocDSGV();
            return dsgv;
        }

        public void ThemGiaoVien(GiangVienDTO gv)
        {
            dao.ThemGiaoVien(gv);
            dsgv = dao.DocDSGV();
        }

        public void CapNhatGiaoVien(string maCu, GiangVienDTO gvMoi)
        {
            dao.CapNhatGiaoVien(maCu, gvMoi);
            dsgv = dao.DocDSGV();
        }

        public void XoaGiaoVien(string maGV)
        {
            dao.XoaGiaoVien(maGV);
            dsgv = dao.DocDSGV();
        }

        public bool KiemTraTrungMaGV(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV)) return false;
            string ma = maGV.Trim();
            var listGV = DocDSGV();
            var listSV = DocDSSV();
            return listGV.Exists(x => x.MaGV.Trim().Equals(ma, StringComparison.OrdinalIgnoreCase)) ||
                   listSV.Exists(x => x.MaSV.Trim().Equals(ma, StringComparison.OrdinalIgnoreCase)) ||
                   dao.KiemTraTrungMaTrongSQL(ma);
        }

        public List<GiangVienDTO> TimKiemGV(string tuKhoa)
        {
            var listGV = DocDSGV();
            string key = (tuKhoa ?? "").Trim();
            return listGV.FindAll(gv =>
                gv.MaGV.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                gv.Ten.Contains(key, StringComparison.OrdinalIgnoreCase));
        }

        public List<GiangVienDTO> LocGiaoVien(string ma, string ho, string ten, string gioiTinh, string khoa)
        {
            var listGV = DocDSGV();
            return listGV.FindAll(gv =>
                (string.IsNullOrEmpty(ma) || gv.MaGV.ToLower().Contains(ma.ToLower())) &&
                (string.IsNullOrEmpty(ho) || gv.HoLot.ToLower().Contains(ho.ToLower())) &&
                (string.IsNullOrEmpty(ten) || gv.Ten.ToLower().Contains(ten.ToLower())) &&
                (string.IsNullOrEmpty(gioiTinh) || gv.GioiTinh == gioiTinh) &&
                (string.IsNullOrEmpty(khoa) || gv.MaKhoa == khoa)
            );
        }

        public List<ThongKeDeThiDTO> LayThongKeGiaoVien(string maGV, string hocKy = "Tất cả", string namHoc = "Tất cả")
        {
            List<ThongKeDeThiDTO> ds = dao.LayThongKeGiaoVien(maGV);
            return ds.FindAll(x =>
                (string.IsNullOrEmpty(hocKy) || hocKy == "Tất cả" || x.HocKy.Equals(hocKy, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(namHoc) || namHoc == "Tất cả" || x.NamHoc.Equals(namHoc, StringComparison.OrdinalIgnoreCase))
            );
        }
        public int DemSoCauHoiDongGopCuaGV(string maGV, string hocKy = "Tất cả", string namHoc = "Tất cả")
        {
            if (string.IsNullOrWhiteSpace(maGV)) return 0;
            return dao.DemSoCauHoiDongGopCuaGV(maGV.Trim(), hocKy ?? "Tất cả", namHoc ?? "Tất cả");
        }
        // ================= PHẦN SINH VIÊN =================
        public List<SinhVienDTO> DocDSSV()
        {
            if (dssv == null || dssv.Count == 0) dssv = dao.DocDSSV();
            return dssv;
        }

        public void ThemSinhVien(SinhVienDTO sv)
        {
            dao.ThemSinhVien(sv);
            dssv = dao.DocDSSV();
        }

        public void CapNhatSinhVien(string maCu, SinhVienDTO svMoi)
        {
            dao.CapNhatSinhVien(maCu, svMoi);
            dssv = dao.DocDSSV();
        }

        public void XoaSinhVien(string maSV)
        {
            dao.XoaSinhVien(maSV);
            dssv = dao.DocDSSV();
        }

        public bool KiemTraTrungMaSV(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV)) return false;
            string ma = maSV.Trim();
            var listSV = DocDSSV();
            var listGV = DocDSGV();
            return listSV.Exists(x => x.MaSV.Trim().Equals(ma, StringComparison.OrdinalIgnoreCase)) ||
                   listGV.Exists(x => x.MaGV.Trim().Equals(ma, StringComparison.OrdinalIgnoreCase)) ||
                   dao.KiemTraTrungMaTrongSQL(ma);
        }

        public List<SinhVienDTO> TimKiemSV(string tuKhoa)
        {
            var listSV = DocDSSV();
            string key = (tuKhoa ?? "").Trim();
            return listSV.FindAll(sv =>
                sv.MaSV.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                sv.Ten.Contains(key, StringComparison.OrdinalIgnoreCase));
        }

        public List<SinhVienDTO> LocSinhVien(string ma, string ho, string ten, string gioiTinh, string khoa, string lop)
        {
            var listSV = DocDSSV();
            return listSV.FindAll(sv =>
                (string.IsNullOrEmpty(ma) || sv.MaSV.ToLower().Contains(ma.ToLower())) &&
                (string.IsNullOrEmpty(ho) || sv.HoLot.ToLower().Contains(ho.ToLower())) &&
                (string.IsNullOrEmpty(ten) || sv.Ten.ToLower().Contains(ten.ToLower())) &&
                (string.IsNullOrEmpty(gioiTinh) || sv.GioiTinh == gioiTinh) &&
                (string.IsNullOrEmpty(khoa) || sv.MaKhoa == khoa) &&
                (string.IsNullOrEmpty(lop) || sv.Lop == lop)
            );
        }

        public List<TienDoHocTapDTO> LayKetQuaHocTap(string maSV, string hocKy = "Tất cả", string namHoc = "Tất cả")
        {
            List<TienDoHocTapDTO> ds = dao.LayTienDoSinhVien(maSV);
            return ds.FindAll(x =>
                (string.IsNullOrEmpty(hocKy) || hocKy == "Tất cả" || x.HocKy.Equals(hocKy, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(namHoc) || namHoc == "Tất cả" || x.NamHoc.Equals(namHoc, StringComparison.OrdinalIgnoreCase))
            );
        }

        public SinhVienDTO? LayThongTinSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV)) return null;
            string key = maSV.Trim();
            return DocDSSV().Find(x => string.Equals(x.MaSV?.Trim(), key, StringComparison.OrdinalIgnoreCase));
        }

        public record KetQuaTienDoSinhVien(
            List<TienDoHocTapDTO> DanhSach,
            int TongTinChiDat,
            double DiemTrungBinh,
            string DiemTrungBinhText
        );

        public static string TinhDiemChu(double diemH10)
        {
            if (diemH10 >= 8.5) return "A";
            if (diemH10 >= 7.0) return "B";
            if (diemH10 >= 5.5) return "C";
            if (diemH10 >= 4.0) return "D";
            return "F";
        }

        public static string TinhKetQuaMon(double diemH10) => diemH10 >= 4.0 ? "Đạt" : "Rớt";

        public void LamMoiCacheNhanSu()
        {
            dsgv = null;
            dssv = null;
        }

        public KetQuaTienDoSinhVien TinhTienDoHocTapSinhVien(string maSV, string hocKy = "Tất cả", string namHoc = "Tất cả")
        {
            List<TienDoHocTapDTO> kqht = LayKetQuaHocTap(maSV, hocKy, namHoc) ?? new List<TienDoHocTapDTO>();
            double tongDiem = 0;
            int tongTinChiDat = 0;
            int soMonDaThi = 0;

            foreach (var kq in kqht)
            {
                if (kq.DiemThi >= 4.0)
                    tongTinChiDat += kq.TinChi;

                tongDiem += kq.DiemThi;
                soMonDaThi++;
            }

            double diemTB = soMonDaThi > 0 ? Math.Round(tongDiem / soMonDaThi, 2) : 0;
            return new KetQuaTienDoSinhVien(
                kqht,
                tongTinChiDat,
                diemTB,
                soMonDaThi > 0 ? diemTB.ToString() : "0"
            );
        }

        // ================= CRUD KHOA & LỚP QUA TẦNG BUS =================
        public (bool ok, string msg) ThemKhoaAnToan(string maKhoa, string tenKhoa)
        {
            string ma = (maKhoa ?? "").Trim().ToUpperInvariant();
            string ten = (tenKhoa ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng nhập đầy đủ Mã khoa và Tên khoa!");

            if (dao.CheckTonTaiKhoa(ma))
                return (false, $"Mã khoa '{ma}' đã tồn tại trong hệ thống!");

            bool ok = dao.InsertKhoa(new KhoaDTO { MaKhoa = ma, TenKhoa = ten });
            if (ok) DocDSKhoa();
            return (ok, ok ? "Thêm khoa thành công!" : "Thêm khoa thất bại.");
        }

        public (bool ok, string msg) CapNhatKhoaAnToan(string maKhoa, string tenKhoa)
        {
            string ma = (maKhoa ?? "").Trim();
            string ten = (tenKhoa ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng chọn khoa và nhập Tên khoa!");

            bool ok = dao.UpdateKhoa(new KhoaDTO { MaKhoa = ma, TenKhoa = ten });
            if (ok) DocDSKhoa();
            return (ok, ok ? "Cập nhật khoa thành công!" : "Cập nhật khoa thất bại.");
        }

        public (bool ok, string msg) XoaKhoaAnToan(string maKhoa)
        {
            string ma = (maKhoa ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma))
                return (false, "Vui lòng chọn khoa cần xóa!");

            if (dao.KhoaDangDuocSuDung(ma))
                return (false, $"Không thể xóa khoa '{ma}' vì đang có giảng viên, sinh viên, lớp hoặc môn học thuộc khoa này!");

            bool ok = dao.DeleteKhoa(ma);
            if (ok) DocDSKhoa();
            return (ok, ok ? "Đã xóa khoa thành công!" : "Xóa khoa thất bại.");
        }

        public (bool ok, string msg) ThemLopAnToan(string maLop, string maKhoa)
        {
            string ma = (maLop ?? "").Trim().ToUpperInvariant();
            string khoa = (maKhoa ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ma))
                return (false, "Vui lòng nhập Mã lớp!");

            if (dao.CheckTonTaiLop(ma))
                return (false, $"Mã lớp '{ma}' đã tồn tại trong hệ thống!");

            bool ok = dao.InsertLop(new LopDTO { MaLop = ma, TenLop = ma, MaKhoa = khoa });
            if (ok) DocDSLop();
            return (ok, ok ? "Thêm lớp thành công!" : "Thêm lớp thất bại.");
        }

        public (bool ok, string msg) CapNhatLopAnToan(string maLop, string maKhoa)
        {
            string ma = (maLop ?? "").Trim();
            string khoa = (maKhoa ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ma))
                return (false, "Vui lòng chọn lớp cần cập nhật!");

            bool ok = dao.UpdateLop(new LopDTO { MaLop = ma, TenLop = ma, MaKhoa = khoa });
            if (ok) DocDSLop();
            return (ok, ok ? "Cập nhật lớp thành công!" : "Cập nhật lớp thất bại.");
        }

        public (bool ok, string msg) XoaLopAnToan(string maLop)
        {
            string ma = (maLop ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma))
                return (false, "Vui lòng chọn lớp cần xóa!");

            if (dao.LopDangDuocSuDung(ma))
                return (false, $"Không thể xóa lớp '{ma}' vì đang có sinh viên thuộc lớp này!");

            bool ok = dao.DeleteLop(ma);
            if (ok) DocDSLop();
            return (ok, ok ? "Đã xóa lớp thành công!" : "Xóa lớp thất bại.");
        }

        // ================= HOÀN THÀNH KHÓA HỌC =================
        /// <summary>Một khóa học (môn) hoàn thành khi SV thi chính thức đạt ở đủ số học kỳ này.</summary>
        public const int SoHocKyYeuCau = 3;
        /// <summary>Điểm tối thiểu ở mỗi học kỳ (lấy điểm cao nhất của SV trong kỳ đó).</summary>
        public const double DiemDatMoiKy = 5.0;

        public List<KhoaHocDTO> LayTienDoKhoaHoc(string maSV)
            => string.IsNullOrWhiteSpace(maSV)
                ? new List<KhoaHocDTO>()
                : dao.LayTienDoKhoaHoc(maSV, DiemDatMoiKy, SoHocKyYeuCau);

        /// <summary>Trả về (số khóa đã hoàn thành, tổng số khóa) — ví dụ 1/7.</summary>
        public (int daHoanThanh, int tong) DemKhoaHocHoanThanh(string maSV)
        {
            var ds = LayTienDoKhoaHoc(maSV);
            return (ds.Count(x => x.HoanThanh), ds.Count);
        }

        public string MoTaKhoaHocHoanThanh(string maSV)
        {
            var (xong, tong) = DemKhoaHocHoanThanh(maSV);
            return $"Đã hoàn thành {xong}/{tong} khóa học";
        }
    }
}