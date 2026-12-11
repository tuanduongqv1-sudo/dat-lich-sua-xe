CREATE DATABASE QuanLyDatLichSuaXe;
GO
USE QuanLyDatLichSuaXe;
GO

-- 1. Khách hàng — không có tài khoản, nhận diện bằng số điện thoại
CREATE TABLE KhachHang (
    MaKH         VARCHAR(10)   PRIMARY KEY,
    HoTen        NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(15)   NOT NULL UNIQUE,
    DiaChi       NVARCHAR(200) NULL
);

-- 2. Nhân viên — đăng nhập bằng số điện thoại
CREATE TABLE NhanVien (
    MaNV         VARCHAR(10)   PRIMARY KEY,
    HoTen        NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(15)   NOT NULL UNIQUE,
    MatKhauHash  VARCHAR(255)  NOT NULL,
    LaQuanLy     BIT           NOT NULL DEFAULT 0
);

-- 3. Xe máy — QĐ04: biển số duy nhất, mỗi xe thuộc một khách
CREATE TABLE XeMay (
    MaXe    VARCHAR(10)  PRIMARY KEY,
    BienSo  VARCHAR(15)  NOT NULL UNIQUE,
    HangXe  NVARCHAR(50) NULL,
    DongXe  NVARCHAR(50) NULL,
    SoKm    INT          NOT NULL DEFAULT 0,
    MaKH    VARCHAR(10)  NOT NULL,
    CONSTRAINT FK_XeMay_KhachHang
        FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- 4. Hạng mục — danh mục chung của dịch vụ và phụ tùng
CREATE TABLE HangMuc (
    MaHM       VARCHAR(10)   PRIMARY KEY,
    TenHM      NVARCHAR(100) NOT NULL,
    Loai       NVARCHAR(20)  NOT NULL
        CHECK (Loai IN (N'Dịch vụ', N'Phụ tùng')),
    DonViTinh  NVARCHAR(20)  NULL,
    DonGia     DECIMAL(18,0) NOT NULL CHECK (DonGia > 0),
    TrangThai  NVARCHAR(20)  NOT NULL DEFAULT N'Đang áp dụng'
        CHECK (TrangThai IN (N'Đang áp dụng', N'Ngừng áp dụng'))
);

-- 5. Lịch hẹn — khách tạo, nhân viên tiêu thụ
CREATE TABLE LichHen (
    MaLH         VARCHAR(10)   PRIMARY KEY,
    MaXe         VARCHAR(10)   NOT NULL,
    MaHM         VARCHAR(10)   NOT NULL,
    ThoiGianHen  DATETIME      NOT NULL,
    GhiChu       NVARCHAR(255) NULL,
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Đã xác nhận'
        CHECK (TrangThai IN (N'Đã xác nhận', N'Đã tiếp nhận',
                             N'Đã hủy', N'Không đến')),
    CONSTRAINT FK_LichHen_XeMay
        FOREIGN KEY (MaXe) REFERENCES XeMay(MaXe),
    CONSTRAINT FK_LichHen_HangMuc
        FOREIGN KEY (MaHM) REFERENCES HangMuc(MaHM)
);

-- 6. Phiếu sửa chữa — mỗi lịch hẹn tối đa một phiếu
CREATE TABLE PhieuSuaChua (
    MaPhieu           VARCHAR(10)   PRIMARY KEY,
    MaLH              VARCHAR(10)   NOT NULL UNIQUE,
    MaNVPhuTrach      VARCHAR(10)   NOT NULL,
    ThoiGianTiepNhan  DATETIME      NOT NULL DEFAULT GETDATE(),
    SoKmHienTai       INT           NULL,
    TinhTrangBanDau   NVARCHAR(500) NULL,
    GhiChuKyThuat     NVARCHAR(500) NULL,
    TrangThai         NVARCHAR(20)  NOT NULL DEFAULT N'Mới tiếp nhận'
        CHECK (TrangThai IN (N'Mới tiếp nhận', N'Đang sửa chữa',
                             N'Hoàn thành', N'Đã bàn giao')),
    CONSTRAINT FK_PSC_LichHen
        FOREIGN KEY (MaLH) REFERENCES LichHen(MaLH),
    CONSTRAINT FK_PSC_NhanVien
        FOREIGN KEY (MaNVPhuTrach) REFERENCES NhanVien(MaNV)
);

-- 7. Hạng mục của phiếu — quan hệ hợp thành, xóa phiếu thì xóa theo
CREATE TABLE ChiTietPhieu (
    MaCT            VARCHAR(10)   PRIMARY KEY,
    MaPhieu         VARCHAR(10)   NOT NULL,
    MaHM            VARCHAR(10)   NOT NULL,
    SoLuong         INT           NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    DonGia          DECIMAL(18,0) NOT NULL,          -- QĐ02: giá chốt lúc thêm
    LyDoDeXuat      NVARCHAR(255) NULL,
    TrangThaiDuyet  NVARCHAR(20)  NOT NULL DEFAULT N'Không cần duyệt'
        CHECK (TrangThaiDuyet IN (N'Không cần duyệt', N'Chờ duyệt',
                                  N'Đồng ý', N'Từ chối')),
    CONSTRAINT FK_CTP_Phieu
        FOREIGN KEY (MaPhieu) REFERENCES PhieuSuaChua(MaPhieu) ON DELETE CASCADE,
    CONSTRAINT FK_CTP_HangMuc
        FOREIGN KEY (MaHM) REFERENCES HangMuc(MaHM)
);

-- 8. Hóa đơn — mỗi phiếu một hóa đơn
CREATE TABLE HoaDon (
    MaHD          VARCHAR(10)   PRIMARY KEY,
    MaPhieu       VARCHAR(10)   NOT NULL UNIQUE,
    MaNVLap       VARCHAR(10)   NOT NULL,
    NgayLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    TongTien      DECIMAL(18,0) NOT NULL,
    PhuongThucTT  NVARCHAR(20)  NOT NULL
        CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản')),
    CONSTRAINT FK_HoaDon_Phieu
        FOREIGN KEY (MaPhieu) REFERENCES PhieuSuaChua(MaPhieu),
    CONSTRAINT FK_HoaDon_NhanVien
        FOREIGN KEY (MaNVLap) REFERENCES NhanVien(MaNV)
);
GO