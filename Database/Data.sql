USE QuanLyDatLichSuaXe;
GO

-- Nhân viên: mật khẩu của tất cả là 123456
INSERT INTO NhanVien (MaNV, HoTen, SoDienThoai, MatKhauHash, LaQuanLy) VALUES
('NV0001', N'Nguyễn Văn Quản', '0901000001', '$2b$11$Iy0ISEh2UCVzShkNf7hcGebqzsikOVB89mEKNkVXUXbDTwNH9Zbim', 1),
('NV0002', N'Trần Thị Thu',    '0901000002', '$2b$11$gxZ1Tj4QXKIFMcc6v9jsy.RLmJu0mD7voAzZJo87.DSio.Pv9ih.a', 0),
('NV0003', N'Lê Văn Kỹ',       '0901000003', '$2b$11$BAY.iObN49tqjbUMEIbyueIHeYpI7NqIJoZwj/vlBA9.Cf9HiCbbu', 0);

-- Dịch vụ
INSERT INTO HangMuc (MaHM, TenHM, Loai, DonGia) VALUES
('HM0001', N'Thay dầu nhớt',           N'Dịch vụ', 130000),
('HM0002', N'Bảo dưỡng định kỳ',       N'Dịch vụ', 450000),
('HM0003', N'Kiểm tra và sửa phanh',   N'Dịch vụ', 120000),
('HM0004', N'Thay lốp xe',             N'Dịch vụ',  80000),
('HM0005', N'Kiểm tra và thay ắc quy', N'Dịch vụ',  70000),
('HM0006', N'Bảo dưỡng động cơ',       N'Dịch vụ', 550000),
('HM0007', N'Vệ sinh hệ truyền động',  N'Dịch vụ', 250000),
('HM0008', N'Kiểm tra tổng quát',      N'Dịch vụ',  50000);

-- Phụ tùng
INSERT INTO HangMuc (MaHM, TenHM, Loai, DonViTinh, DonGia) VALUES
('HM0009', N'Dầu nhớt Honda 0.8L', N'Phụ tùng', N'Chai',  110000),
('HM0010', N'Bộ má phanh trước',   N'Phụ tùng', N'Bộ',    150000),
('HM0011', N'Lốp sau 90/90-14',    N'Phụ tùng', N'Chiếc', 420000),
('HM0012', N'Ắc quy 12V-5Ah',      N'Phụ tùng', N'Bình',  480000),
('HM0013', N'Bugi NGK',            N'Phụ tùng', N'Cái',    65000),
('HM0014', N'Dây curoa',           N'Phụ tùng', N'Sợi',   320000),
('HM0015', N'Lọc gió',             N'Phụ tùng', N'Cái',   120000);

-- Khách và xe có sẵn để các màn hình không rỗng lúc mới chạy.
-- Khách mới sẽ tự sinh khi đặt lịch.
INSERT INTO KhachHang (MaKH, HoTen, SoDienThoai, DiaChi) VALUES
('KH0001', N'Hoàng Văn Nam', '0912000001', N'12 Trần Duy Hưng, Hà Nội'),
('KH0002', N'Đỗ Thị Lan',    '0912000002', N'45 Nguyễn Trãi, Hà Nội');

INSERT INTO XeMay (MaXe, BienSo, HangXe, DongXe, SoKm, MaKH) VALUES
('XE0001', '29H1-123.45', N'Honda',  N'Vision',     18500, 'KH0001'),
('XE0002', '29K1-678.90', N'Honda',  N'Wave Alpha', 42000, 'KH0001'),
('XE0003', '30F1-222.33', N'Yamaha', N'Janus',       9000, 'KH0002');

-- Hai lịch hẹn sắp tới để thử màn hình tiếp nhận
INSERT INTO LichHen (MaLH, MaXe, MaHM, ThoiGianHen, GhiChu) VALUES
('LH0001', 'XE0001', 'HM0001', DATEADD(HOUR, 2, GETDATE()), N'Xe kêu lạ khi lên ga'),
('LH0002', 'XE0003', 'HM0002', DATEADD(DAY,  1, GETDATE()), NULL);
GO