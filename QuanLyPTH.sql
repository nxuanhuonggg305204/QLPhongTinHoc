USE QuanLyPTH


INSERT INTO Quyen (maQuyen, tenQuyen) VALUES
('Q001', 'Sinh Vien'),
('Q002', 'Giang Vien'),
('Q003', 'Admin');

INSERT INTO TaiKhoan (maTK, matKhau, maQuyen) VALUES
('TK002', 'Admin123', 'Q003'),
('TK003', 'SinhVien1', 'Q001'),
('TK005', 'GiangVien1', 'Q002');


INSERT INTO SinhVien (maSV, tenSV, phai, ngaySinh, diaChi, maTK) VALUES
('SV001', 'Nguyen Van A', 'Nam', '2002-01-01', 'Ha Noi', 'TK003'),
('SV002', 'Tran Thi B', 'Nu', '2001-05-20', 'Da Nang', 'TK003'),
('SV003', 'Le Van C', 'Nam', '2000-09-15', 'Hai Phong', 'TK003'),
('SV004', 'Pham Thi D', 'Nu', '2002-03-10', 'Ho Chi Minh', 'TK003'),
('SV005', 'Hoang Van E', 'Nam', '2003-12-25', 'Can Tho', 'TK003');

INSERT INTO GiangVien (maGV, tenGV, phai, ngaySinh, diaChi, maTK) VALUES
('GV001', 'Nguyen Van F', 'Nam', '1980-02-10', 'Ha Noi', 'TK005'),
('GV002', 'Tran Thi G', 'Nu', '1985-07-15', 'Da Nang', 'TK005'),
('GV003', 'Pham Van H', 'Nam', '1975-11-20', 'Hai Phong', 'TK005'),
('GV004', 'Le Thi I', 'Nu', '1990-06-05', 'Ho Chi Minh', 'TK005'),
('GV005', 'Hoang Van J', 'Nam', '1983-09-30', 'Can Tho', 'TK005');

INSERT INTO PhongThucHanh (maPhong, trangThai) VALUES
('PTH001', 'San Sang'),
('PTH002', 'Dang Su Dung'),
('PTH003', 'Can Bao Tri'),
('PTH004', 'Da Dat Cho'),
('PTH005', 'San Sang');


INSERT INTO MonThucHanh (maMon, tenMon, ngayBatDau, ngayKetThuc) VALUES
('MT001', 'Lap Trinh C', '2024-01-01', '2024-03-01'),
('MT002', 'Cau Truc DL', '2024-02-01', '2024-04-01'),
('MT003', 'OOP', '2024-03-01', '2024-05-01'),
('MT004', 'Web Dev', '2024-04-01', '2024-06-01'),
('MT005', 'DataBase', '2024-05-01', '2024-07-01');


INSERT INTO PhongGiaoVu (maPhong, tenPhong, maTK) VALUES
('PGV002', 'Phong GV 2', 'TK002'),
('PGV003', 'Phong GV 3', 'TK003'),
('PGV005', 'Phong GV 5', 'TK005');


INSERT INTO LopThucHanh (maLop, maMon, tietHoc, maGV, maPhong) VALUES
('LH001', 'MT001', 'Tiet 1-2', 'GV001', 'PTH002'),
('LH002', 'MT002', 'Tiet 3-4', 'GV002', 'PTH002'),
('LH003', 'MT003', 'Tiet 5-6', 'GV003', 'PTH003'),
('LH004', 'MT004', 'Tiet 7-8', 'GV004', 'PTH003'),
('LH005', 'MT005', 'Tiet 9-10', 'GV005', 'PTH005');

INSERT INTO LopThucHanh (maLop, maMon, tietHoc, maGV, maPhong) VALUES
('LH006', 'MT006', 'Tiet 1-2', 'GV001', 'PTH002'),
('LH007', 'MT007', 'Tiet 3-4', 'GV001', 'PTH003'),
('LH008', 'MT008', 'Tiet 5-6', 'GV001', 'PTH003'),
('LH009', 'MT009', 'Tiet 7-8', 'GV002', 'PTH002'),
('LH010', 'MT010', 'Tiet 9-10', 'GV001', 'PTH05');

INSERT INTO DangKy ( maSV, maLop, diem) VALUES
('SV001', 'LH001', 9.0),
('SV002', 'LH002', 8.5),
('SV003', 'LH003', 7.0),
('SV004', 'LH004', 6.5),
('SV005', 'LH005', 9.5);



				--- PROCEDURE---
-- Kiểm tra tên và mật khẩu, phân quyền khi đăng nhập (table.TaiKhoan)
CREATE PROC proc_login 
@user nvarchar(50) ,
@password nvarchar(255)  ,
@access nvarchar(50)
as
BEGIN
SELECT*FROM TaiKhoan WHERE maTK=@user
and matKhau=@password and maQuyen=@access
END

--drop procedure proc_login

GO
USE [master]
GO
ALTER DATABASE [QuanLyPTH] SET  READ_WRITE 
GO

--load bảng sinh viên
CREATE PROC proc_loadstudentlist
as 
BEGIN
	SELECT * FROM SinhVien
END

exec proc_loadstudentlist

--load bảng giảng viên
CREATE PROC proc_loadTeacherlist
as 
BEGIN
	SELECT * FROM GiangVien
END

exec proc_loadstudentlist

-- load bang lop thuc hanh
CREATE PROC proc_LoadClassList
as 
BEGIN
	SELECT * FROM LopThucHanh
END

exec proc_LoadClassList


-- Them sinh vien moi
create proc proc_AddSinhVien
@MaSV nvarchar(50),
@tenSV nvarchar(255),
@phai nvarchar(50),
@ngaySinh date,
@diaChi nvarchar(255)
as
begin
	insert into SinhVien(maSV, tenSV, phai, ngaySinh, diaChi)
	values(@maSV, @tenSV, @phai, @ngaySinh, @diaChi)
end

-- Xoa sinh vien
create PROC proc_deleteStudent
@MaSV nvarchar(50)
as
BEGIN
DELETE FROM SinhVien WHERE
maSV=@MaSV
END

-- update SV
create proc proc_updateStudent
@MaSV nvarchar(50),
@tenSV nvarchar(255),
@phai nvarchar(50),
@ngaySinh date,
@diaChi nvarchar(255)
as
begin
	UPDATE SinhVien
	SET
	maSV = @MaSV, tenSV = @tenSV, phai = @phai, ngaySinh = @ngaySinh, diaChi = @diaChi
	WHERE maSV = @MaSV
end

-- Du lieu giang vien

-- Them giang vien moi
create proc proc_AddNewLecture
@MaGV nvarchar(50),
@tenGV nvarchar(255),
@phai nvarchar(50),
@ngaySinh date,
@diaChi nvarchar(255)
as
begin
	insert into GiangVien(maGV, tenGV, phai, ngaySinh, diaChi)
	values(@maGV, @tenGV, @phai, @ngaySinh, @diaChi)
end

-- Xoa giang vien
create PROC proc_deleteLecture
@MaGV nvarchar(50)
as
BEGIN
DELETE FROM GiangVien WHERE
maGV=@MaGV
END

-- update GV
create proc proc_UpdateLecture
@MaGV nvarchar(50),
@tenGV nvarchar(255),
@phai nvarchar(50),
@ngaySinh date,
@diaChi nvarchar(255)
as
begin
	UPDATE GiangVien
	SET
	maGV = @MaGV, tenGV = @tenGV, phai = @phai, ngaySinh = @ngaySinh, diaChi = @diaChi
	WHERE maGV = @MaGV
end

-- Thong tin tai khoan ca nhan
--Load dl
create proc proc_LoadAccountInfoStudent
@MaTK nvarchar(50)
as
begin
SELECT
SV.tenSV , SV.maSV ,TK.maTK, SV.diaChi
FROM TaiKhoan TK, SinhVien SV
WHERE TK.maTK=SV.maTK and
TK.maTK=@MaTK
end

drop proc proc_LoadAccountInfoStudent

--update dl 235
create proc proc_UpdateAccountStudentInfo
@MaSV nvarchar(50),
@diaChi nvarchar(255)
as
begin
	UPDATE SinhVien
	SET
	diaChi = @diaChi
	WHERE maSV = @MaSV
end

--check pass old
create proc proc_CheckOldPassword
@MaSV nvarchar(50),
@password nvarchar(255)
as
begin
	SELECT TK.matKhau, SV.MaSV FROM TaiKhoan TK, SinhVien SV WHERE
maSV=@MaSV and matKhau=@password
end

-- update pass
CREATE PROC proc_UpdateAccountStudentPassword
    @MaSV NVARCHAR(50),
    @password NVARCHAR(255),
    @newpassword NVARCHAR(50)
AS
BEGIN
    UPDATE T
    SET T.matKhau = @newpassword
    FROM TaiKhoan T
    INNER JOIN SinhVien S
        ON T.maTK = S.maTK
    WHERE S.maSV = @MaSV AND T.matKhau = @password;
END

drop proc proc_UpdateAccountStudentPassword

-- load lich hoc
create proc proc_loadLichHoc
@maLop nvarchar(50),
@maMon nvarchar(50),
@tenMon nvarchar(255),
@tietHoc nvarchar(255),
@tenGV nvarchar(255),
@maPhong nvarchar(50),
@ngayBatDau date,
@ngayKetThuc date,
as
begin
	select L.maLop = 
	from LopThucHanh L, MonThucHanh M, GiangVien GV
end

SELECT
    SV.maSV,
    SV.tenSV,
    LH.maLop,
    M.tenMon,
    LH.tietHoc,
    GV.tenGV,
    PTH.maPhong,
    M.ngayBatDau,
    M.ngayKetThuc
FROM
    SinhVien SV
JOIN
    DangKy DK ON SV.maSV = DK.maSV
JOIN
    LopThucHanh LH ON DK.maLop = LH.maLop
JOIN
    MonThucHanh M ON LH.maMon = M.maMon
JOIN
    GiangVien GV ON LH.maGV = GV.maGV
JOIN
    PhongThucHanh PTH ON LH.maPhong = PTH.maPhong
WHERE
    SV.maSV = 'SV001'
ORDER BY
    M.ngayBatDau;
