using System;
using System.Data.SqlClient;

namespace QL_Thi_Trac_Nghiem.DAO
{
    public class MyConnection
    {
        // Chuỗi kết nối giữ nguyên thông số của bạn
        private static string connectionSTR = @"Data Source=localhost;Initial Catalog=QL_ThiTracNghiem;Integrated Security=True;Encrypt=False";

        // Hàm này chỉ làm đúng 1 nhiệm vụ: Cung cấp chìa khóa kết nối cho các DAO
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionSTR);
        }

        // ===== Tự bổ sung cột/bảng cho Luyện tập + Tài liệu học tập (idempotent, giống phần 6 của QL_ThiTracNghiem_Unified.sql) =====
        private static bool daKhoiTao;

        public static void DamBaoCauTruc()
        {
            if (daKhoiTao) return;
            const string sql = @"
IF COL_LENGTH('Bai_Thi', 'Loai_Bai') IS NULL
    ALTER TABLE Bai_Thi ADD Loai_Bai NVARCHAR(20) NOT NULL CONSTRAINT DF_Bai_Thi_Loai_Bai DEFAULT N'Thi';

IF COL_LENGTH('De_Thi', 'Cho_Luyen_Tap') IS NULL
    ALTER TABLE De_Thi ADD Cho_Luyen_Tap BIT NOT NULL CONSTRAINT DF_De_Thi_Cho_Luyen_Tap DEFAULT 0;

IF COL_LENGTH('De_Thi', 'Ngay_Dang_Luyen_Tap') IS NULL
    ALTER TABLE De_Thi ADD Ngay_Dang_Luyen_Tap DATETIME NULL;

IF OBJECT_ID('Tai_Lieu', 'U') IS NULL
    CREATE TABLE Tai_Lieu (
        Ma_TL      INT IDENTITY(1,1) PRIMARY KEY,
        Ten_TL     NVARCHAR(200) NOT NULL,
        Ma_Mon     VARCHAR(20)   NOT NULL,
        Nam_Hoc    VARCHAR(20)   NOT NULL,
        Hoc_Ky     NVARCHAR(50)  NOT NULL,
        Loai       NVARCHAR(10)  NOT NULL,       -- PDF | Video
        Duong_Dan  NVARCHAR(500) NOT NULL,       -- tên file (giữ đuôi .pdf/.mp4...) hoặc link http(s)
        Ma_GV      VARCHAR(20)   NULL,
        Trang_Thai NVARCHAR(30)  NOT NULL DEFAULT N'Chờ duyệt',   -- Chờ duyệt | Đã duyệt | Từ chối
        Ngay_Tai   DATETIME      NOT NULL DEFAULT GETDATE()
    );

IF COL_LENGTH('Tai_Lieu', 'Noi_Dung') IS NULL
    ALTER TABLE Tai_Lieu ADD Noi_Dung VARBINARY(MAX) NULL;   -- nội dung file tài liệu lưu thẳng trong CSDL";
            using (SqlConnection conn = MyConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            daKhoiTao = true;
        }
    }
}