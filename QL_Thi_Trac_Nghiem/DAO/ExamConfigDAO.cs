using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QL_Thi_Trac_Nghiem.DAO
{
    public class ExamConfigDAO
    {
        private DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        private object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        private int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // ==================== 1. KỲ THI (Ky_Thi) ====================
        public DataTable GetAllKyThi()
        {
            return ExecuteQuery("SELECT Ma_KT, Ten_KT, Ngay_Thi, Ngay_Ket_Thuc, Nam_Hoc FROM Ky_Thi ORDER BY Ngay_Thi DESC");
        }

        public (DateTime? ngayBatDau, DateTime? ngayKetThuc) GetKhoangThoiGianKyThi(string? maKT)
        {
            if (string.IsNullOrWhiteSpace(maKT))
                return (null, null);

            DataTable dt = ExecuteQuery(
                "SELECT Ngay_Thi, Ngay_Ket_Thuc FROM Ky_Thi WHERE Ma_KT = @MaKT",
                new SqlParameter("@MaKT", maKT.Trim()));

            if (dt.Rows.Count == 0)
                return (null, null);

            DataRow row = dt.Rows[0];
            DateTime? bd = row["Ngay_Thi"] != DBNull.Value ? Convert.ToDateTime(row["Ngay_Thi"]).Date : (DateTime?)null;
            DateTime? kt = row.Table.Columns.Contains("Ngay_Ket_Thuc") && row["Ngay_Ket_Thuc"] != DBNull.Value
                ? Convert.ToDateTime(row["Ngay_Ket_Thuc"]).Date
                : bd;
            return (bd, kt);
        }

        public bool IsDuplicateNgayThi(DateTime ngayThi, string? excludeMaKT = null)
        {
            string sql = "SELECT COUNT(*) FROM Ky_Thi WHERE CAST(Ngay_Thi AS DATE) = CAST(@NgayThi AS DATE)";
            var p = new List<SqlParameter> { new SqlParameter("@NgayThi", ngayThi.Date) };
            if (!string.IsNullOrEmpty(excludeMaKT))
            {
                sql += " AND Ma_KT <> @MaKT";
                p.Add(new SqlParameter("@MaKT", excludeMaKT));
            }
            return Convert.ToInt32(ExecuteScalar(sql, p.ToArray())) > 0;
        }

        public bool HasStudentsInKyThi(string maKT)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM Bai_Thi bt
                JOIN De_Thi dt ON bt.Ma_De = dt.Ma_De
                WHERE dt.Ma_KT = @MaKT";
            return Convert.ToInt32(ExecuteScalar(sql, new SqlParameter("@MaKT", maKT))) > 0;
        }

        public bool InsertKyThi(string maKT, string ten, DateTime ngayThi, DateTime? ngayKetThuc = null, string? namHoc = null)
        {
            DateTime bd = ngayThi.Date;
            DateTime kt = (ngayKetThuc ?? ngayThi).Date;
            string namHocChuan = string.IsNullOrWhiteSpace(namHoc)
                ? $"{bd.Year}-{bd.Year + 1}"
                : namHoc.Trim();

            const string sql = @"
                INSERT INTO Ky_Thi (Ma_KT, Ten_KT, Ngay_Thi, Ngay_Ket_Thuc, Nam_Hoc)
                VALUES (@MaKT, @Ten, @NgayThi, @NgayKetThuc, @NamHoc)";
            return ExecuteNonQuery(sql,
                new SqlParameter("@MaKT", maKT),
                new SqlParameter("@Ten", ten),
                new SqlParameter("@NgayThi", bd),
                new SqlParameter("@NgayKetThuc", kt),
                new SqlParameter("@NamHoc", namHocChuan)) > 0;
        }

        public bool UpdateKyThi(string maKT, string ten, DateTime ngayThi, DateTime? ngayKetThuc = null, string? namHoc = null)
        {
            DateTime bd = ngayThi.Date;
            DateTime kt = (ngayKetThuc ?? ngayThi).Date;
            string namHocChuan = string.IsNullOrWhiteSpace(namHoc)
                ? $"{bd.Year}-{bd.Year + 1}"
                : namHoc.Trim();

            const string sql = @"
                UPDATE Ky_Thi
                SET Ten_KT = @Ten,
                    Ngay_Thi = @NgayThi,
                    Ngay_Ket_Thuc = @NgayKetThuc,
                    Nam_Hoc = @NamHoc
                WHERE Ma_KT = @MaKT";

            bool ok = ExecuteNonQuery(sql,
                new SqlParameter("@MaKT", maKT),
                new SqlParameter("@Ten", ten),
                new SqlParameter("@NgayThi", bd),
                new SqlParameter("@NgayKetThuc", kt),
                new SqlParameter("@NamHoc", namHocChuan)) > 0;

            if (ok)
            {
                ExecuteNonQuery(@"
                    UPDATE De_Thi
                    SET Ngay_Bat_Dau = @NgayBatDau,
                        Ngay_Ket_Thuc = @NgayKetThuc
                    WHERE Ma_KT = @MaKT",
                    new SqlParameter("@MaKT", maKT),
                    new SqlParameter("@NgayBatDau", bd),
                    new SqlParameter("@NgayKetThuc", kt));
            }

            return ok;
        }

        public bool DeleteKyThi(string maKT)
        {
            const string sql = "DELETE FROM Ky_Thi WHERE Ma_KT = @MaKT";
            return ExecuteNonQuery(sql, new SqlParameter("@MaKT", maKT)) > 0;
        }

        // ==================== 2. MÔN HỌC & MA TRẬN ĐỀ (Mon, Ma_Tran) ====================
        public DataTable GetAllMon()
        {
            return ExecuteQuery("SELECT Ma_Mon, Ten_Mon FROM Mon ORDER BY Ma_Mon");
        }

        public DataTable GetAllMaTran()
        {
            const string sql = @"
                SELECT mt.Ma_MT, mt.Ma_Mon, m.Ten_Mon,
                       mt.Ty_le_co_ban, mt.Ty_le_van_dung, mt.Ty_le_vd_nang_cao
                FROM Ma_Tran mt
                LEFT JOIN Mon m ON mt.Ma_Mon = m.Ma_Mon
                ORDER BY mt.Ma_MT";
            return ExecuteQuery(sql);
        }

        public bool SaveMaTran(string maMT, string maMon, double tyLeCoBan, double tyLeVanDung, double tyLeVDNangCao)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM Ma_Tran WHERE Ma_MT = @MaMT)
                    UPDATE Ma_Tran
                    SET Ma_Mon = @MaMon,
                        Ty_le_co_ban = @CB,
                        Ty_le_van_dung = @VD,
                        Ty_le_vd_nang_cao = @VDNC
                    WHERE Ma_MT = @MaMT
                ELSE
                    INSERT INTO Ma_Tran (Ma_MT, Ma_Mon, Ty_le_co_ban, Ty_le_van_dung, Ty_le_vd_nang_cao)
                    VALUES (@MaMT, @MaMon, @CB, @VD, @VDNC)";
            object pMaMon = string.IsNullOrWhiteSpace(maMon) ? (object)DBNull.Value : maMon.Trim();
            return ExecuteNonQuery(sql,
                new SqlParameter("@MaMT", maMT),
                new SqlParameter("@MaMon", pMaMon),
                new SqlParameter("@CB", tyLeCoBan),
                new SqlParameter("@VD", tyLeVanDung),
                new SqlParameter("@VDNC", tyLeVDNangCao)) > 0;
        }

        public bool DeleteMaTran(string maMT)
        {
            const string sql = "DELETE FROM Ma_Tran WHERE Ma_MT = @MaMT";
            return ExecuteNonQuery(sql, new SqlParameter("@MaMT", maMT)) > 0;
        }

        // ==================== 3. ĐỀ THI & CHI TIẾT ĐỀ (De_Thi, CT_DT) ====================
        public List<string> GetRandomQuestionIds(string maMon, string mucDo, int soLuong)
        {
            var ids = new List<string>();
            if (soLuong <= 0) return ids;

            bool laNangCao = mucDo.Equals("Nâng cao", StringComparison.OrdinalIgnoreCase)
                          || mucDo.Equals("Vận dụng cao", StringComparison.OrdinalIgnoreCase)
                          || mucDo.Equals("Vận dụng nâng cao", StringComparison.OrdinalIgnoreCase);

            string sql = laNangCao
                ? "SELECT TOP (@SL) Ma_CH FROM CAU_HOI WHERE Ma_Mon = @MaMon AND Muc_Do IN (N'Nâng cao', N'Vận dụng cao', N'Vận dụng nâng cao') ORDER BY NEWID()"
                : "SELECT TOP (@SL) Ma_CH FROM CAU_HOI WHERE Ma_Mon = @MaMon AND Muc_Do = @MucDo ORDER BY NEWID()";

            DataTable dt = laNangCao
                ? ExecuteQuery(sql, new SqlParameter("@SL", soLuong), new SqlParameter("@MaMon", maMon))
                : ExecuteQuery(sql, new SqlParameter("@SL", soLuong), new SqlParameter("@MaMon", maMon), new SqlParameter("@MucDo", mucDo));

            foreach (DataRow row in dt.Rows)
                ids.Add(row["Ma_CH"]?.ToString() ?? string.Empty);
            return ids;
        }

        public void DongBoTrangThaiDeThiTheoNgay(DateTime ngayHienTai)
        {
            DateTime today = ngayHienTai.Date;

            const string sql = @"
                UPDATE dt
                SET dt.Ngay_Bat_Dau = COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi, CAST(@Today AS DATE)),
                    dt.Ngay_Ket_Thuc = COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi, CAST(@Today AS DATE)),
                    dt.Trang_Thai = CASE
                        WHEN LTRIM(RTRIM(ISNULL(dt.Trang_Thai, ''))) IN (N'Đã đăng tải', N'Đã được duyệt', N'Đã hết hạn') THEN
                            CASE
                                WHEN CAST(@Today AS DATE) > CAST(COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi, @Today) AS DATE)
                                    THEN N'Đã hết hạn'
                                WHEN CAST(@Today AS DATE) >= CAST(COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi, @Today) AS DATE)
                                    THEN N'Đã đăng tải'
                                ELSE N'Đã được duyệt'
                            END
                        ELSE dt.Trang_Thai
                    END
                FROM De_Thi dt
                LEFT JOIN Ky_Thi kt ON dt.Ma_KT = kt.Ma_KT";

            ExecuteNonQuery(sql, new SqlParameter("@Today", today));
        }

        public bool InsertDeThiWithDetails(
            string maDe, string maKT, string maMT, string maMon, string maGV,
            int soLuongCH, int thoiGianLamBai, List<string> danhSachMaCH,
            DateTime? ngayBatDau = null, DateTime? ngayKetThuc = null, string? trangThai = null)
        {
            var ktRange = GetKhoangThoiGianKyThi(maKT);
            DateTime bd = (ngayBatDau ?? ktRange.ngayBatDau ?? DateTime.Today).Date;
            DateTime kt = (ngayKetThuc ?? ktRange.ngayKetThuc ?? bd).Date;

            string trangThaiChuan = !string.IsNullOrWhiteSpace(trangThai)
                ? trangThai.Trim()
                : (string.Equals(maGV, "ADMIN", StringComparison.OrdinalIgnoreCase)
                    ? (DateTime.Today > kt ? "Đã hết hạn" : (DateTime.Today >= bd ? "Đã đăng tải" : "Đã được duyệt"))
                    : "Chờ duyệt");

            using (SqlConnection conn = MyConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertDe = @"
                            INSERT INTO De_Thi (Ma_De, Ma_KT, Ma_MT, Ma_Mon, Ma_GV, So_Cau_Hoi, Thoi_Gian, Ngay_Bat_Dau, Ngay_Ket_Thuc, Trang_Thai)
                            VALUES (@MaDe, @MaKT, @MaMT, @MaMon, @MaGV, @SL, @TG, @NgayBatDau, @NgayKetThuc, @TrangThai)";
                        using (SqlCommand cmdDe = new SqlCommand(insertDe, conn, trans))
                        {
                            cmdDe.Parameters.AddWithValue("@MaDe", maDe);
                            cmdDe.Parameters.AddWithValue("@MaKT", string.IsNullOrWhiteSpace(maKT) ? (object)DBNull.Value : maKT);
                            cmdDe.Parameters.AddWithValue("@MaMT", string.IsNullOrWhiteSpace(maMT) ? (object)DBNull.Value : maMT);
                            cmdDe.Parameters.AddWithValue("@MaMon", maMon);
                            cmdDe.Parameters.AddWithValue("@MaGV", string.IsNullOrWhiteSpace(maGV) ? (object)DBNull.Value : maGV);
                            cmdDe.Parameters.AddWithValue("@SL", soLuongCH);
                            cmdDe.Parameters.AddWithValue("@TG", thoiGianLamBai);
                            cmdDe.Parameters.AddWithValue("@NgayBatDau", bd);
                            cmdDe.Parameters.AddWithValue("@NgayKetThuc", kt);
                            cmdDe.Parameters.AddWithValue("@TrangThai", trangThaiChuan);
                            cmdDe.ExecuteNonQuery();
                        }

                        const string insertCT = "INSERT INTO CT_DT (Ma_De, Ma_CH) VALUES (@MaDe, @MaCH)";
                        foreach (string maCH in danhSachMaCH)
                        {
                            using (SqlCommand cmdCT = new SqlCommand(insertCT, conn, trans))
                            {
                                cmdCT.Parameters.AddWithValue("@MaDe", maDe);
                                cmdCT.Parameters.AddWithValue("@MaCH", maCH);
                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool UpdateDeThi(string maDe, string maKT, string maMT, string maMon, int soLuongCH, int thoiGianLamBai)
        {
            var ktRange = GetKhoangThoiGianKyThi(maKT);
            DateTime today = DateTime.Today;

            string sql = @"
                UPDATE De_Thi
                SET Ma_Mon = @MaMon,
                    Ma_MT = @MaMT,
                    Ma_KT = @MaKT,
                    So_Cau_Hoi = @SoCau,
                    Thoi_Gian = @ThoiGian";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaDe", maDe.Trim()),
                new SqlParameter("@MaMon", string.IsNullOrWhiteSpace(maMon) ? (object)DBNull.Value : maMon.Trim()),
                new SqlParameter("@MaMT", string.IsNullOrWhiteSpace(maMT) ? (object)DBNull.Value : maMT.Trim()),
                new SqlParameter("@MaKT", string.IsNullOrWhiteSpace(maKT) ? (object)DBNull.Value : maKT.Trim()),
                new SqlParameter("@SoCau", soLuongCH),
                new SqlParameter("@ThoiGian", thoiGianLamBai)
            };

            if (ktRange.ngayBatDau.HasValue && ktRange.ngayKetThuc.HasValue)
            {
                sql += @",
                    Ngay_Bat_Dau = @NgayBatDau,
                    Ngay_Ket_Thuc = @NgayKetThuc,
                    Trang_Thai = CASE
                        WHEN LTRIM(RTRIM(ISNULL(Trang_Thai, ''))) IN (N'Đã đăng tải', N'Đã được duyệt', N'Đã hết hạn') THEN
                            CASE
                                WHEN @Today > @NgayKetThuc THEN N'Đã hết hạn'
                                WHEN @Today >= @NgayBatDau THEN N'Đã đăng tải'
                                ELSE N'Đã được duyệt'
                            END
                        ELSE Trang_Thai
                    END";
                parameters.Add(new SqlParameter("@NgayBatDau", ktRange.ngayBatDau.Value.Date));
                parameters.Add(new SqlParameter("@NgayKetThuc", ktRange.ngayKetThuc.Value.Date));
                parameters.Add(new SqlParameter("@Today", today));
            }

            sql += " WHERE Ma_De = @MaDe";

            return ExecuteNonQuery(sql, parameters.ToArray()) > 0;
        }

        public DataTable GetAllDeThi()
        {
            DongBoTrangThaiDeThiTheoNgay(DateTime.Today);
            const string sql = @"
                SELECT dt.*,
                       COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi) AS Ngay_Bat_Dau_Hien_Thi,
                       COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi) AS Ngay_Ket_Thuc_Hien_Thi
                FROM De_Thi dt
                LEFT JOIN Ky_Thi kt ON dt.Ma_KT = kt.Ma_KT
                ORDER BY dt.Ma_De DESC";
            return ExecuteQuery(sql);
        }

        public DataTable GetChiTietDeThi(string maDe)
        {
            const string sql = @"
                SELECT ch.Ma_CH, ch.Muc_Do, ch.Noi_Dung,
                       ch.Dap_An_A, ch.Dap_An_B, ch.Dap_An_C, ch.Dap_An_D, ch.Dap_An_Dung
                FROM CT_DT ct
                JOIN CAU_HOI ch ON ct.Ma_CH = ch.Ma_CH
                WHERE ct.Ma_De = @MaDe";
            return ExecuteQuery(sql, new SqlParameter("@MaDe", maDe));
        }

        public DataTable GetDeThiByGiaoVien(string maGV)
        {
            DongBoTrangThaiDeThiTheoNgay(DateTime.Today);
            const string sql = @"
                SELECT dt.*,
                       COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi) AS Ngay_Bat_Dau_Hien_Thi,
                       COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi) AS Ngay_Ket_Thuc_Hien_Thi
                FROM De_Thi dt
                LEFT JOIN Ky_Thi kt ON dt.Ma_KT = kt.Ma_KT
                WHERE UPPER(LTRIM(RTRIM(ISNULL(dt.Ma_GV, '')))) = UPPER(LTRIM(RTRIM(@MaGV)))
                ORDER BY dt.Ma_De DESC";
            return ExecuteQuery(sql, new SqlParameter("@MaGV", (maGV ?? "").Trim()));
        }

        public DataRow? GetDeThiTheoMa(string maDe)
        {
            if (string.IsNullOrWhiteSpace(maDe)) return null;

            DataTable dt = ExecuteQuery(@"
                SELECT dt.Ma_De,
                       dt.Trang_Thai,
                       COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi) AS NgayBD,
                       COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi) AS NgayKT
                FROM De_Thi dt
                LEFT JOIN Ky_Thi kt ON dt.Ma_KT = kt.Ma_KT
                WHERE dt.Ma_De = @MaDe",
                new SqlParameter("@MaDe", maDe.Trim()));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public bool CapNhatLuyenTap(string maDe, bool choLuyenTap)
        {
            return ExecuteNonQuery(@"
                UPDATE De_Thi
                SET Cho_Luyen_Tap = @Cho,
                    Ngay_Dang_Luyen_Tap = CASE WHEN @Cho = 1 THEN GETDATE() ELSE NULL END
                WHERE Ma_De = @MaDe",
                new SqlParameter("@MaDe", maDe.Trim()),
                new SqlParameter("@Cho", choLuyenTap)) > 0;
        }

        public bool LaDeLuyenTap(string maDe)
        {
            object? v = ExecuteScalar("SELECT Cho_Luyen_Tap FROM De_Thi WHERE Ma_De = @MaDe",
                new SqlParameter("@MaDe", (maDe ?? "").Trim()));
            return v != null && v != DBNull.Value && Convert.ToBoolean(v);
        }

        public bool CapNhatTrangThaiVaHanThi(string maDe, string trangThai, DateTime? ngayBD, DateTime? ngayKT)
        {
            return ExecuteNonQuery(@"
                UPDATE De_Thi
                SET Trang_Thai = @TrangThai,
                    Ngay_Bat_Dau = COALESCE(Ngay_Bat_Dau, @NgayBD),
                    Ngay_Ket_Thuc = COALESCE(Ngay_Ket_Thuc, @NgayKT)
                WHERE Ma_De = @MaDe",
                new SqlParameter("@MaDe", maDe.Trim()),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@NgayBD", ngayBD.HasValue ? (object)ngayBD.Value.Date : DBNull.Value),
                new SqlParameter("@NgayKT", ngayKT.HasValue ? (object)ngayKT.Value.Date : DBNull.Value)) > 0;
        }

        public int DemSoBaiThiTheoDe(string maDe)
        {
            if (string.IsNullOrWhiteSpace(maDe)) return 0;

            object? val = ExecuteScalar(
                "SELECT COUNT(1) FROM Bai_Thi WHERE Ma_De = @MaDe",
                new SqlParameter("@MaDe", maDe.Trim()));

            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : 0;
        }

        public bool XoaDeThiVaChiTiet(string maDe)
        {
            if (string.IsNullOrWhiteSpace(maDe)) return false;

            using SqlConnection conn = MyConnection.GetConnection();
            conn.Open();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using (SqlCommand cmdCT = new SqlCommand("DELETE FROM CT_DT WHERE Ma_De = @MaDe", conn, trans))
                {
                    cmdCT.Parameters.AddWithValue("@MaDe", maDe.Trim());
                    cmdCT.ExecuteNonQuery();
                }

                int rows;
                using (SqlCommand cmdDe = new SqlCommand("DELETE FROM De_Thi WHERE Ma_De = @MaDe", conn, trans))
                {
                    cmdDe.Parameters.AddWithValue("@MaDe", maDe.Trim());
                    rows = cmdDe.ExecuteNonQuery();
                }

                trans.Commit();
                return rows > 0;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public DataTable GetDeThiHopLeChoSinhVien(DateTime ngayHienTai)
        {
            return ExecuteQuery(@"
                SELECT dt.Ma_De,
                       ISNULL(m.Ten_Mon, dt.Ma_Mon) AS Ten_Mon,
                       ISNULL(kt.Ten_KT, dt.Ma_KT) AS Hoc_Ky,
                       ISNULL(kt.Nam_Hoc, '') AS Nam_Hoc,
                       dt.So_Cau_Hoi,
                       dt.Thoi_Gian
                FROM De_Thi dt
                LEFT JOIN Mon m ON dt.Ma_Mon = m.Ma_Mon
                LEFT JOIN Ky_Thi kt ON dt.Ma_KT = kt.Ma_KT
                WHERE LTRIM(RTRIM(ISNULL(dt.Trang_Thai, ''))) = N'Đã đăng tải'
                  AND CAST(@Today AS DATE) >= CAST(COALESCE(dt.Ngay_Bat_Dau, kt.Ngay_Thi, @Today) AS DATE)
                  AND CAST(@Today AS DATE) <= CAST(COALESCE(dt.Ngay_Ket_Thuc, kt.Ngay_Ket_Thuc, kt.Ngay_Thi, @Today) AS DATE)
                ORDER BY dt.Ma_De DESC",
                new SqlParameter("@Today", ngayHienTai.Date));
        }
    }
}