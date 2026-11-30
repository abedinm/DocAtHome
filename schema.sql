-- ============================================================
--  DocAtHome — database schema (SQL Server 2016 or newer)
--
--  Creates the seven tables the application reads and writes.
--  Run it once in an EMPTY database, then load SEED_DATA.sql:
--
--    sqlcmd -S . -E -Q "CREATE DATABASE DocAtHome"
--    sqlcmd -S . -E -d DocAtHome -i schema.sql
--    sqlcmd -S . -E -d DocAtHome -i SEED_DATA.sql
--
--  In SSMS: create the database, select it, open this file, Execute.
--  Column types match the database the project was built against.
-- ============================================================

CREATE TABLE Admins (
    AdminID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Admins PRIMARY KEY,
    FullName  VARCHAR(100) NULL,
    Email     VARCHAR(100) NULL CONSTRAINT UQ_Admins_Email UNIQUE,
    Password  VARCHAR(100) NULL
);

CREATE TABLE Doctors (
    DoctorID            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
    FirstName           VARCHAR(50)  NOT NULL,
    LastName            VARCHAR(50)  NOT NULL,
    Email               VARCHAR(100) NOT NULL,
    PhoneNumber         VARCHAR(20)  NOT NULL,
    Specialty           VARCHAR(50)  NOT NULL,
    HospitalAffiliation VARCHAR(100) NOT NULL,
    YearsOfExperience   INT          NOT NULL,
    IsAvailable         BIT          NULL CONSTRAINT DF_Doctors_IsAvailable DEFAULT (1),
    Password            VARCHAR(100) NULL
);

CREATE TABLE Nurses (
    NurseID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Nurses PRIMARY KEY,
    FirstName         VARCHAR(50)  NOT NULL,
    LastName          VARCHAR(50)  NOT NULL,
    Email             VARCHAR(100) NOT NULL,
    PhoneNumber       VARCHAR(20)  NOT NULL,
    LicenseNumber     VARCHAR(20)  NOT NULL,
    YearsOfExperience INT          NOT NULL,
    IsAvailable       BIT          NULL CONSTRAINT DF_Nurses_IsAvailable DEFAULT (1),
    Password          VARCHAR(100) NULL
);

CREATE TABLE Patients (
    PatientID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
    FirstName      VARCHAR(50)   NOT NULL,
    LastName       VARCHAR(50)   NOT NULL,
    Email          VARCHAR(100)  NOT NULL,
    PhoneNumber    VARCHAR(20)   NOT NULL,
    Address        VARCHAR(200)  NOT NULL,
    City           VARCHAR(50)   NOT NULL,
    State          VARCHAR(50)   NOT NULL,
    ZipCode        VARCHAR(10)   NOT NULL,
    DateOfBirth    DATE          NOT NULL,
    MedicalHistory NVARCHAR(MAX) NOT NULL,
    Password       VARCHAR(100)  NULL
);

-- Doctor visits. NurseID is optional (a doctor visit may bring a nurse).
-- Status values are the constants in BookingStatus.cs.
CREATE TABLE Appointments (
    AppointmentID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
    PatientID       INT           NOT NULL CONSTRAINT FK_Appointments_Patients REFERENCES Patients (PatientID),
    DoctorID        INT           NOT NULL CONSTRAINT FK_Appointments_Doctors  REFERENCES Doctors  (DoctorID),
    NurseID         INT           NULL     CONSTRAINT FK_Appointments_Nurses   REFERENCES Nurses   (NurseID),
    AppointmentDate DATE          NOT NULL,
    AppointmentTime TIME          NOT NULL,
    Description     NVARCHAR(500) NOT NULL,
    Status          VARCHAR(20)   NOT NULL
);

-- Nurse-only home visits.
CREATE TABLE NurseBookings (
    BookingID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NurseBookings PRIMARY KEY,
    PatientID   INT          NOT NULL CONSTRAINT FK_NurseBookings_Patients REFERENCES Patients (PatientID),
    NurseID     INT          NOT NULL CONSTRAINT FK_NurseBookings_Nurses   REFERENCES Nurses   (NurseID),
    BookingDate DATE         NOT NULL,
    ServiceType VARCHAR(100) NULL,
    Status      VARCHAR(20)  NULL CONSTRAINT DF_NurseBookings_Status DEFAULT ('Pending')
);

-- One row per payment. RelatedType is 'Appointment' or 'NurseBooking' and
-- RelatedID is the id in that table.
CREATE TABLE Payments (
    PaymentID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
    PatientID   INT           NOT NULL CONSTRAINT FK_Payments_Patients REFERENCES Patients (PatientID),
    RelatedType VARCHAR(20)   NOT NULL,
    RelatedID   INT           NOT NULL,
    Amount      DECIMAL(10,2) NOT NULL,
    Method      VARCHAR(20)   NOT NULL,
    Status      VARCHAR(20)   NOT NULL,
    PaidAt      DATETIME      NULL,
    CreatedAt   DATETIME      NOT NULL CONSTRAINT DF_Payments_CreatedAt DEFAULT (GETDATE())
);
