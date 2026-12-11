/* This script creates the KTSMS database with its Saccos, Vehicles and CrewMembers tables. */

-- Create the KTSMS database if it does not exist
if DB_ID('KtsmsDb') is null
	create database KtsmsDb;
go

-- Switch to the KTSMS database
use KtsmsDb;
go

-- ---------------------------------------------------------------------------
-- Create the tables, their constraints and indexes
-- ---------------------------------------------------------------------------
-- 1. Create the Saccos table
if OBJECT_ID('Saccos') is null
begin
	create table dbo.Saccos
	(
		SaccoId int not null identity(1,1),
		SaccoName nvarchar(150) not null,
		RegistrationNumber nvarchar(30) not null,
		SaccoType nvarchar(10) not null,
		County nvarchar(50) not null,
		PhysicalAddress nvarchar(200) not null,
		TelephoneNumber nvarchar(13) not null,
		RegistrationDate date not null,
		OperationalStatus nvarchar(10) not null constraint DF_Saccos_OperationalStatus default ('Active'),

		constraint PK_Saccos primary key (SaccoId),
		constraint UQ_Saccos_RegistrationNumber unique (RegistrationNumber),           -- A registration number is used once
		constraint CK_Saccos_SaccoType check (SaccoType in ('Matatu', 'BodaBoda')),
		constraint CK_Saccos_OperationalStatus check (OperationalStatus in ('Active', 'Inactive')),
		constraint CK_Saccos_RegistrationDate check (RegistrationDate <= getdate())    -- No future dates
	);

	-- Index the SACCO name because the SACCO screen searches on it
	create nonclustered index IX_Saccos_SaccoName on dbo.Saccos(SaccoName);
end
else
	print('The ''Saccos'' table already exists and will not be recreated');
go

-- 2. Create the Vehicles table
if OBJECT_ID('Vehicles') is null
begin
	create table dbo.Vehicles
	(
		VehicleId int not null identity(1,1),
		RegistrationNumber nvarchar(12) not null,
		VehicleCategory nvarchar(12) not null,
		Make nvarchar(50) not null,
		Model nvarchar(50) not null,
		YearOfManufacture int not null,
		SeatingCapacity int null,                                                      -- Matatus only
		SaccoId int not null,
		OperationalStatus nvarchar(10) not null constraint DF_Vehicles_OperationalStatus default ('Active'),

		constraint PK_Vehicles primary key (VehicleId),
		constraint UQ_Vehicles_RegistrationNumber unique (RegistrationNumber),          -- A number plate is used once
		constraint CK_Vehicles_VehicleCategory check (VehicleCategory in ('Matatu', 'Motorcycle')),
		constraint CK_Vehicles_OperationalStatus check (OperationalStatus in ('Active', 'Inactive')),
		constraint CK_Vehicles_YearOfManufacture check (YearOfManufacture between 1990 and 2100),
		-- A Matatu has 14 to 60 seats and a motorcycle has no seating capacity
		constraint CK_Vehicles_SeatingCapacity check
			((VehicleCategory = 'Matatu' and SeatingCapacity between 14 and 60)
			or (VehicleCategory = 'Motorcycle' and SeatingCapacity is null)),
		-- Every vehicle belongs to one SACCO
		constraint FK_Vehicles_Saccos foreign key (SaccoId) references dbo.Saccos(SaccoId)
	);

	-- Index the foreign key used to list a SACCO's vehicles
	create nonclustered index IX_Vehicles_SaccoId on dbo.Vehicles(SaccoId);
end
else
	print('The ''Vehicles'' table already exists and will not be recreated');
go

-- 3. Create the CrewMembers table
if OBJECT_ID('CrewMembers') is null
begin
	create table dbo.CrewMembers
	(
		CrewId int not null identity(1,1),
		FullName nvarchar(100) not null,
		NationalIdNumber nvarchar(8) not null,
		TelephoneNumber nvarchar(13) not null,
		CrewRole nvarchar(10) not null,
		SaccoId int not null,
		VehicleId int null,                                                             -- Empty when the crew member is unassigned
		EmploymentDate date not null,
		OperationalStatus nvarchar(10) not null constraint DF_CrewMembers_OperationalStatus default ('Active'),

		constraint PK_CrewMembers primary key (CrewId),
		constraint UQ_CrewMembers_NationalIdNumber unique (NationalIdNumber),            -- A national ID is used once
		-- A national ID number has 7 or 8 digits only
		constraint CK_CrewMembers_NationalIdNumber check (len(NationalIdNumber) in (7, 8) and NationalIdNumber not like '%[^0-9]%'),
		constraint CK_CrewMembers_CrewRole check (CrewRole in ('Driver', 'Conductor', 'Rider')),
		constraint CK_CrewMembers_OperationalStatus check (OperationalStatus in ('Active', 'Inactive')),
		constraint CK_CrewMembers_EmploymentDate check (EmploymentDate <= getdate()),  -- No future dates
		-- Every crew member belongs to one SACCO and may be assigned to one vehicle
		constraint FK_CrewMembers_Saccos foreign key (SaccoId) references dbo.Saccos(SaccoId),
		constraint FK_CrewMembers_Vehicles foreign key (VehicleId) references dbo.Vehicles(VehicleId)
	);

	-- Index the name searched on the crew screen and the two foreign keys
	create nonclustered index IX_CrewMembers_FullName on dbo.CrewMembers(FullName);
	create nonclustered index IX_CrewMembers_SaccoId on dbo.CrewMembers(SaccoId);
	create nonclustered index IX_CrewMembers_VehicleId on dbo.CrewMembers(VehicleId);

	-- Allow only one active Driver, Conductor or Rider on each vehicle
	create unique nonclustered index UX_CrewMembers_ActiveRolePerVehicle
	on dbo.CrewMembers(VehicleId, CrewRole)
	where VehicleId is not null and OperationalStatus = 'Active';
end
else
	print('The ''CrewMembers'' table already exists and will not be recreated');
go
