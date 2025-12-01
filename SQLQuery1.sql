CREATE DATABASE ClinicManagement;
GO

USE ClinicManagement;
GO

CREATE TABLE Patient (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    PatientCode NVARCHAR(20) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    BirthDate DATE,
    Gender NVARCHAR(10),
    Phone NVARCHAR(20),
    Address NVARCHAR(200),
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Doctor (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Speciality NVARCHAR(100),
    Phone NVARCHAR(20)
);

CREATE TABLE Appointment (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT NOT NULL,
    DoctorID INT,
    AppointmentDate DATETIME NOT NULL,
    Reason NVARCHAR(200),
    Status NVARCHAR(20) DEFAULT 'Pending',

    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES Doctor(DoctorID)
);

CREATE TABLE MedicalRecord (
    RecordID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT NOT NULL,
    DoctorID INT,
    Diagnosis NVARCHAR(500),
    Prescription NVARCHAR(500),
    VisitDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (PatientID) REFERENCES Patient(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES Doctor(DoctorID)
);

CREATE TABLE UserAccount (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role NVARCHAR(20) NOT NULL  -- Admin / Doctor / Receptionist
);

INSERT INTO Patient (PatientCode, FullName, BirthDate, Gender, Phone, Address)
VALUES
('BN001', 'Nguyen Van An', '1990-05-12', 'Nam', '0901122334', 'Da Nang'),
('BN002', 'Tran Thi B', '1985-11-20', 'Nữ', '0912345678', 'Hue'),
('BN003', 'Le Van C', '2000-01-02', 'Nam', '0988776655', 'Quang Nam');

INSERT INTO Doctor (FullName, Speciality, Phone)
VALUES
('BS Nguyen Thanh', 'Nội khoa', '0905001234'),
('BS Tran Minh', 'Da liễu', '0935012345');

INSERT INTO Appointment (PatientID, DoctorID, AppointmentDate, Reason, Status)
VALUES
(1, 1, '2025-01-10 08:30', 'Đau đầu', 'Pending'),
(2, 2, '2025-01-10 09:00', 'Nổi mẩn', 'Done');

INSERT INTO UserAccount (Username, PasswordHash, Role)
VALUES
('thaibinh', '1', 'Admin'),
('bacsi', '1', 'Doctor'),
('nhanvien', '1', 'Receptionist');

INSERT INTO MedicalRecord (PatientID, DoctorID, Diagnosis, Prescription, VisitDate)
VALUES
(
    1, -- PatientID: Nguyễn Văn An
    1, -- DoctorID: BS Nguyễn Thanh (Nội khoa)
    N'Căng thẳng cấp tính và đau đầu do thiếu ngủ', -- Chẩn đoán
    N'Paracetamol 500mg (1 viên x 2 lần/ngày); Nghỉ ngơi hợp lý, tránh stress.', -- Đơn thuốc
    '2025-01-10 10:00:00' -- Ngày khám (sau giờ hẹn)
),
(
    2, -- PatientID: Trần Thị B
    2, -- DoctorID: BS Trần Minh (Da liễu)
    N'Viêm da cơ địa nhẹ', -- Chẩn đoán
    N'Thuốc bôi Hydrocortisone 1% (2 lần/ngày); Giữ ẩm da.', -- Đơn thuốc
    '2025-01-10 11:30:00' -- Ngày khám (sau giờ hẹn)
),
(
    3, -- PatientID: Lê Văn C
    1, -- DoctorID: BS Nguyễn Thanh (Nội khoa)
    N'Cảm lạnh thông thường', -- Chẩn đoán
    N'Thuốc cảm cúm tổng hợp (3 lần/ngày); Bổ sung Vitamin C.', -- Đơn thuốc
    '2025-02-15 14:00:00' -- Ngày khám (Lịch sử khám sau đó)
),
(
    1, -- PatientID: Nguyễn Văn An (Khám lại)
    1, -- DoctorID: BS Nguyễn Thanh
    N'Tái khám, sức khỏe ổn định', -- Chẩn đoán
    N'Duy trì lối sống lành mạnh.', -- Đơn thuốc
    '2025-03-01 09:30:00' -- Ngày khám lại
);
