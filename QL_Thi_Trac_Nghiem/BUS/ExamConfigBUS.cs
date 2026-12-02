using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using QL_Thi_Trac_Nghiem.DAO;
using QL_Thi_Trac_Nghiem.DTO;

namespace QL_Thi_Trac_Nghiem.BUS
{
    public class ExamConfigBUS
    {
        private readonly ExamConfigDAO _dao = new ExamConfigDAO();

        // ==================== 1. NGHIỆP VỤ KỲ THI ====================
        public DataTable LayDanhSachKyThi() => _dao.GetAllKyThi();

        public (bool ok, string msg) LuuKyThi(
            string maKT, string ten, DateTime ngayThi, bool isEdit,
            string? namHoc = null, DateTime? ngayKetThuc = null)
        {
            if (string.IsNullOrWhiteSpace(maKT) || string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng nhập đầy đủ mã và tên kỳ thi.");

            DateTime bd = ngayThi.Date;
            DateTime kt = (ngayKetThuc ?? ngayThi).Date;

            if (kt < bd)
                return (false, "Ngày kết thúc không được nhỏ hơn ngày bắt đầu (ngày thi).");

            if (_dao.IsDuplicateNgayThi(bd, isEdit ? maKT : null))
                return (false, "Đã có kỳ thi diễn ra vào ngày này.");

            bool saved = isEdit
                ? _dao.UpdateKyThi(maKT, ten, bd, kt, namHoc)
                : _dao.InsertKyThi(maKT, ten, bd, kt, namHoc);

            return (saved, saved ? "Lưu kỳ thi thành công." : "Không thể lưu kỳ thi.");
        }

        public (bool ok, string msg) XoaKyThiAnToan(string maKT)
        {
            if (_dao.HasStudentsInKyThi(maKT))
                return (false, "Không thể xóa kỳ thi vì đã có thí sinh tham gia/làm bài.");
            bool ok = _dao.DeleteKyThi(maKT);
            return (ok, ok ? "Đã xóa kỳ thi." : "Xóa kỳ thi thất bại.");
        }

        // ==================== 2. NGHIỆP VỤ MA TRẬN ĐỀ ====================
        public DataTable LayDanhSachMon() => _dao.GetAllMon();

        public DataTable LayDanhSachMaTran() => _dao.GetAllMaTran();

        public (bool ok, string msg) LuuMaTran(string maMT, string maMon, double coBan, double vanDung, double vdNangCao)
        {
            if (string.IsNullOrWhiteSpace(maMT))
                return (false, "Vui lòng nhập mã ma trận.");

            double tongTyLe = coBan + vanDung + vdNangCao;
            if (Math.Abs(tongTyLe - 100.0) > 0.001)
                return (false, $"Tổng tỷ lệ độ khó phải đúng 100% (hiện tại: {tongTyLe}%).");

            bool ok = _dao.SaveMaTran(maMT, maMon, coBan, vanDung, vdNangCao);
            return (ok, ok ? "Lưu ma trận đề thành công." : "Lưu ma trận đề thất bại.");
        }

        public bool XoaMaTran(string maMT) => _dao.DeleteMaTran(maMT);

        // ==================== 3. NGHIỆP VỤ SINH ĐỀ & QUẢN LÝ ĐỀ THI ====================
        public void DongBoTrangThaiDeThi() => _dao.DongBoTrangThaiDeThiTheoNgay(DateTime.Today);

        public (bool ok, string msg) SinhVaLuuDeThi(
            string maDe, string maKT, string maMT, string maMon, string maGV,
            int soLuongCH, int thoiGianLamBai,
            double tyLeCoBan, double tyLeVanDung, double tyLeVDNangCao,
            List<string>? danhSachChonTay = null)
        {
            if (string.IsNullOrWhiteSpace(maDe))
                return (false, "Mã đề không được để trống.");

            if (soLuongCH <= 0 || thoiGianLamBai <= 0)
                return (false, "Số lượng câu hỏi và thời gian làm bài phải lớn hơn 0.");

            if (thoiGianLamBai < soLuongCH * 0.5)
                return (false, "Thời gian làm bài quá ngắn so với số lượng câu hỏi.");

            List<string> dsCauHoi;
            if (danhSachChonTay != null && danhSachChonTay.Count > 0)
            {
                dsCauHoi = danhSachChonTay.Distinct().ToList();
                if (dsCauHoi.Count != soLuongCH)
                    return (false, $"Số câu hỏi đã chọn ({dsCauHoi.Count}) không khớp số lượng đề ({soLuongCH}).");
            }
            else
            {
                int slCB = (int)Math.Round(soLuongCH * tyLeCoBan / 100.0);
                int slVD = (int)Math.Round(soLuongCH * tyLeVanDung / 100.0);
                int slVDNC = Math.Max(0, soLuongCH - slCB - slVD);

                var cbIds = _dao.GetRandomQuestionIds(maMon, "Cơ bản", slCB);
                var vdIds = _dao.GetRandomQuestionIds(maMon, "Vận dụng", slVD);
                var vdncIds = _dao.GetRandomQuestionIds(maMon, "Nâng cao", slVDNC);

                if (cbIds.Count < slCB || vdIds.Count < slVD || vdncIds.Count < slVDNC)
                    return (false, "Ngân hàng câu hỏi không đủ số lượng theo tỷ lệ ma trận đã chọn.");

                dsCauHoi = cbIds.Union(vdIds).Union(vdncIds).ToList();
            }

            var ktRange = _dao.GetKhoangThoiGianKyThi(maKT);
            string? trangThaiKhoiTao = null;
            if (string.Equals(maGV, "ADMIN", StringComparison.OrdinalIgnoreCase) && ktRange.ngayBatDau.HasValue)
            {
                DateTime today = DateTime.Today;
                DateTime kt = (ktRange.ngayKetThuc ?? ktRange.ngayBatDau.Value).Date;
                if (today > kt) trangThaiKhoiTao = "Đã hết hạn";
                else if (today >= ktRange.ngayBatDau.Value.Date) trangThaiKhoiTao = "Đã đăng tải";
                else trangThaiKhoiTao = "Đã được duyệt";
            }

            bool ok = _dao.InsertDeThiWithDetails(
                maDe.Trim(), maKT, maMT, maMon, maGV, soLuongCH, thoiGianLamBai, dsCauHoi,
                ktRange.ngayBatDau, ktRange.ngayKetThuc, trangThaiKhoiTao);
            return (ok, ok ? "Sinh và lưu đề thi thành công." : "Lưu đề thi thất bại.");
        }

        public DataTable LayDanhSachDeThi() => _dao.GetAllDeThi();

        public DataTable LayChiTietDeThi(string maDe) => _dao.GetChiTietDeThi(maDe);

        public DataTable LayDanhSachDeThiTheoGV(string maGV) => _dao.GetDeThiByGiaoVien(maGV);

        

        public string XuatNoiDungInDeThi(string maDe, string outputPath)
        {
            DataTable dt = _dao.GetChiTietDeThi(maDe);
            var sb = new StringBuilder();
            sb.AppendLine($"=== ĐỀ THI: {maDe} ===");
            int stt = 1;
            foreach (DataRow r in dt.Rows)
                sb.AppendLine($"Câu {stt++} [{r["Muc_Do"]}]: {r["Noi_Dung"]}");
            string content = sb.ToString();
            File.WriteAllText(outputPath, content, Encoding.UTF8);
            return content;
        }

        public static bool LaTrangThaiDaDuyet(string? trangThai)
        {
            string tt = (trangThai ?? "").Trim();
            return tt.Equals("Đã được duyệt", StringComparison.OrdinalIgnoreCase)
                || tt.Equals("Đã đăng tải", StringComparison.OrdinalIgnoreCase)
                || tt.Equals("Đã hết hạn", StringComparison.OrdinalIgnoreCase);
        }

        public string LayTrangThaiDeThi(string maDe)
        {
            DataRow? row = _dao.GetDeThiTheoMa(maDe);
            return row?["Trang_Thai"]?.ToString()?.Trim() ?? "";
        }

        public (bool ok, string msg) CapNhatDeThi(string maDe, string maKT, string maMT, string maMon, int soLuongCH, int thoiGianLamBai)
        {
            if (string.IsNullOrWhiteSpace(maDe))
                return (false, "Vui lòng chọn đề thi cần cập nhật.");

            DataRow? row = _dao.GetDeThiTheoMa(maDe);
            if (row != null && LaTrangThaiDaDuyet(row["Trang_Thai"]?.ToString()))
                return (false, "Đề thi đã được duyệt, không được phép cập nhật!");

            if (soLuongCH <= 0 || thoiGianLamBai <= 0)
                return (false, "Số lượng câu hỏi và thời gian làm bài phải lớn hơn 0.");

            if (thoiGianLamBai < soLuongCH * 0.5)
                return (false, "Thời gian làm bài quá ngắn so với số lượng câu hỏi.");

            bool ok = _dao.UpdateDeThi(maDe, maKT, maMT, maMon, soLuongCH, thoiGianLamBai);
            return (ok, ok ? "Đã cập nhật thông tin đề thi." : "Cập nhật đề thi thất bại.");
        }

        public (bool ok, string msg) XoaDeThiAnToan(string maDe)
        {
            if (string.IsNullOrWhiteSpace(maDe))
                return (false, "Vui lòng chọn đề thi cần xóa!");

            DataRow? row = _dao.GetDeThiTheoMa(maDe);
            if (row != null && LaTrangThaiDaDuyet(row["Trang_Thai"]?.ToString()))
                return (false, "Đề thi đã được duyệt, không được phép xóa!");

            if (_dao.DemSoBaiThiTheoDe(maDe) > 0)
                return (false, "Không thể xóa đề này vì đã có sinh viên thực hiện.");

            bool ok = _dao.XoaDeThiVaChiTiet(maDe);
            return (ok, ok ? "Đã xóa đề thi." : "Xóa đề thi thất bại.");
        }

        public (bool ok, string msg) DuyetVaDangTaiDeThi(string maDe, bool laAdmin)
        {
            if (!laAdmin)
                return (false, "Chỉ Admin mới có quyền duyệt và đăng tải đề thi!");

            if (string.IsNullOrWhiteSpace(maDe))
                return (false, "Vui lòng chọn đề thi cần duyệt/đăng tải!");

            DataRow? row = _dao.GetDeThiTheoMa(maDe);
            if (row == null)
                return (false, "Không tìm thấy đề thi trong hệ thống.");

            if (LaTrangThaiDaDuyet(row["Trang_Thai"]?.ToString()))
                return (false, "Đề thi đã được duyệt trước đó, không thể thao tác lại.");

            DateTime today = DateTime.Today;
            DateTime? ngayBD = row["NgayBD"] != DBNull.Value ? Convert.ToDateTime(row["NgayBD"]).Date : (DateTime?)null;
            DateTime? ngayKT = row["NgayKT"] != DBNull.Value ? Convert.ToDateTime(row["NgayKT"]).Date : ngayBD;

            string trangThaiMoi;
            string thongBao;

            if (ngayKT.HasValue && today > ngayKT.Value)
            {
                trangThaiMoi = "Đã hết hạn";
                thongBao = $"Đề thi '{maDe}' đã quá hạn ({ngayKT.Value:dd/MM/yyyy}), trạng thái cập nhật thành 'Đã hết hạn'.";
            }
            else if (ngayBD.HasValue && today < ngayBD.Value)
            {
                trangThaiMoi = "Đã được duyệt";
                thongBao = $"Đã duyệt đề thi '{maDe}'. Chưa đến ngày thi ({ngayBD.Value:dd/MM/yyyy}), trạng thái hiện tại là 'Đã được duyệt' và sẽ tự động chuyển 'Đã đăng tải' khi đến ngày.";
            }
            else
            {
                trangThaiMoi = "Đã đăng tải";
                thongBao = $"Đã đăng tải đề thi '{maDe}' cho sinh viên.";
            }

            bool ok = _dao.CapNhatTrangThaiVaHanThi(maDe, trangThaiMoi, ngayBD, ngayKT);
            return (ok, ok ? thongBao : "Cập nhật trạng thái đề thi thất bại.");
        }

        public bool LaDeLuyenTap(string maDe) => !string.IsNullOrWhiteSpace(maDe) && _dao.LaDeLuyenTap(maDe);

        /// <summary>
        /// Admin đăng tải 1 đề ĐÃ DUYỆT lên phần luyện tập. Đề vẫn giữ nguyên ở kỳ thi chính thức;
        /// SV được luyện không giới hạn lượt, kết quả luyện tập không tính vào điểm học tập.
        /// Gọi lại trên đề đang ở luyện tập sẽ gỡ đề khỏi phần luyện tập.
        /// </summary>
        public (bool ok, string msg) DangTaiHoacGoLuyenTap(string maDe, bool laAdmin)
        {
            if (!laAdmin)
                return (false, "Chỉ Admin mới có quyền đăng tải đề lên phần luyện tập!");
            if (string.IsNullOrWhiteSpace(maDe))
                return (false, "Vui lòng chọn đề thi!");

            DataRow? row = _dao.GetDeThiTheoMa(maDe);
            if (row == null)
                return (false, "Không tìm thấy đề thi trong hệ thống.");

            if (_dao.LaDeLuyenTap(maDe))
            {
                bool okGo = _dao.CapNhatLuyenTap(maDe, false);
                return (okGo, okGo ? $"Đã gỡ đề '{maDe}' khỏi phần luyện tập." : "Gỡ đề khỏi luyện tập thất bại.");
            }

            if (!LaTrangThaiDaDuyet(row["Trang_Thai"]?.ToString()))
                return (false, "Đề thi phải được duyệt trước khi đăng tải lên phần luyện tập!");

            bool ok = _dao.CapNhatLuyenTap(maDe, true);
            return (ok, ok
                ? $"Đã đăng tải đề '{maDe}' lên phần luyện tập. Đề vẫn giữ nguyên trong kỳ thi chính thức; sinh viên được luyện tập không giới hạn lượt."
                : "Đăng tải lên phần luyện tập thất bại.");
        }

        public List<ThongKeDeThiDTO> LayDanhSachDeThiHopLeChoSV(string kyThi, string namHoc, string monHoc)
        {
            DongBoTrangThaiDeThi();
            DataTable dt = _dao.GetDeThiHopLeChoSinhVien(DateTime.Today);
            var ketQua = new List<ThongKeDeThiDTO>();

            foreach (DataRow r in dt.Rows)
            {
                string maDe = r["Ma_De"]?.ToString()?.Trim() ?? "";
                string tenMon = r["Ten_Mon"]?.ToString()?.Trim() ?? "";
                string hocKy = r["Hoc_Ky"]?.ToString()?.Trim() ?? "";
                string nh = r["Nam_Hoc"]?.ToString()?.Trim() ?? "";
                int soCau = r["So_Cau_Hoi"] != DBNull.Value ? Convert.ToInt32(r["So_Cau_Hoi"]) : 0;
                int thoiGian = r["Thoi_Gian"] != DBNull.Value ? Convert.ToInt32(r["Thoi_Gian"]) : 0;

                if (!string.Equals(kyThi, "Tất cả", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(hocKy, kyThi, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.Equals(namHoc, "Tất cả", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(nh, namHoc, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.Equals(monHoc, "Tất cả", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(tenMon, monHoc, StringComparison.OrdinalIgnoreCase))
                    continue;

                ketQua.Add(new ThongKeDeThiDTO
                {
                    MaDe = maDe,
                    TenMon = tenMon,
                    HocKy = hocKy,
                    NamHoc = nh,
                    SoCauHoi = soCau,
                    ThoiGian = thoiGian
                });
            }

            return ketQua;
        }

    }
}