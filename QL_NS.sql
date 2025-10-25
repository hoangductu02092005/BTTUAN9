-- Tạo mới database
CREATE DATABASE QL_NHANSU;
GO

USE QL_NHANSU;
GO

-- Tạo bảng DEPARMENT (Phòng ban)
CREATE TABLE DEPARMENT (
    DEPTID CHAR(5) NOT NULL PRIMARY KEY,      -- Mã phòng ban (dạng chuỗi)
    NAME NVARCHAR(50)                         -- Tên phòng ban
);
GO

-- Tạo bảng EMPLOYEE (Nhân viên)
CREATE TABLE EMPLOYEE (
    ID CHAR(5) NOT NULL PRIMARY KEY,          -- Mã nhân viên (dạng chuỗi)
    NAME NVARCHAR(50),                        -- Tên nhân viên
    GENDER NVARCHAR(5),                       -- Giới tính
    CITY NVARCHAR(50),                        -- Thành phố
    DEPTID CHAR(5),                           -- Mã phòng ban (chuỗi, khóa ngoại)
    HINHANH NVARCHAR(200),                    -- Hình ảnh hoặc đường dẫn
    CONSTRAINT FK_EMPLOYEE_DEPARMENT FOREIGN KEY (DEPTID)
        REFERENCES DEPARMENT(DEPTID)          -- Khóa ngoại
);
GO
INSERT INTO DEPARMENT (DEPTID, NAME)
VALUES 
('1', N'Phòng Nhân Sự'),
('2', N'Phòng Kế Toán'),
('3', N'Phòng Kỹ Thuật'),
('4', N'Phòng Kinh Doanh');

-- Thêm nhân viên
INSERT INTO EMPLOYEE (ID, NAME, GENDER, CITY, DEPTID, HINHANH)
VALUES
('1', N'Nguyễn Văn A', N'Nam', N'Hà Nội', '1', N'anhA.jpg'),
('2', N'Lê Thị B', N'Nữ', N'Đà Nẵng', '2', N'anhB.png'),
('3', N'Trần Văn C', N'Nam', N'Hồ Chí Minh', '3', N'anhC.png'),
('4', N'Phạm Thị D', N'Nữ', N'Cần Thơ', '1', N'anhD.jpg'),
('5', N'Hoàng Đức Tú', N'Nam', N'Hà Nội', '4', N'tu.jpg');
GO
