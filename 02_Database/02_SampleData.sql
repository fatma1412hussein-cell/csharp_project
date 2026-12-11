/* This script adds sample SACCOs, vehicles and crew members to the KTSMS database. All the data is made up. */

-- Switch to the KTSMS database
use KtsmsDb;
go

-- 1. Add 10 SACCOs (the SaccoId is shown at the end of each row; Kasarani Boda SACCO is Inactive)
insert into dbo.Saccos
(SaccoName, RegistrationNumber, SaccoType, County, PhysicalAddress, TelephoneNumber, RegistrationDate, OperationalStatus)
values
('Nairobi Express Matatu SACCO', 'MAT-1001', 'Matatu', 'Nairobi City', 'Tom Mboya Street, Plot 12, Nairobi', '0700000101', '2015-03-14', 'Active'), -- 1
('Embakasi Commuter SACCO', 'MAT-1002', 'Matatu', 'Machakos', 'Mombasa Road, Syokimau Stage, Machakos', '+254700000102', '2017-07-01', 'Active'), -- 2
('Kibera Boda Riders SACCO', 'BB-1001', 'BodaBoda', 'Nairobi City', 'Kibera Drive, Shop 7, Nairobi', '0100000103', '2019-11-20', 'Active'), -- 3
('Kasarani Boda SACCO', 'BB/1002', 'BodaBoda', 'Kiambu', 'Thika Road, Ruiru Stage, Room 3, Kiambu', '0700000104', '2018-05-09', 'Inactive'), -- 4
('Eastleigh Shuttle SACCO', 'MAT-1003', 'Matatu', 'Nairobi City', 'First Avenue, Eastleigh, Nairobi', '0700000105', '2016-04-18', 'Active'), -- 5
('Ngong Road Matatu SACCO', 'MAT-1004', 'Matatu', 'Kajiado', 'Ngong Town Stage, Unit 2, Kajiado', '0700000106', '2018-09-03', 'Active'), -- 6
('Kangemi Line SACCO', 'MAT-1005', 'Matatu', 'Nairobi City', 'Waiyaki Way, Kangemi, Nairobi', '0700000107', '2014-06-25', 'Active'), -- 7
('Westlands Metro SACCO', 'MAT-1006', 'Matatu', 'Nairobi City', 'Woodvale Grove, Westlands, Nairobi', '+254700000108', '2020-02-11', 'Active'), -- 8
('Githurai Boda SACCO', 'BB-1003', 'BodaBoda', 'Kiambu', 'Githurai 45 Market, Stall 9, Kiambu', '0700000109', '2019-03-30', 'Active'), -- 9
('Kawangware Boda Boda SACCO', 'BB-1004', 'BodaBoda', 'Nairobi City', 'Naivasha Road, Kawangware, Nairobi', '0100000110', '2021-08-16', 'Active'); -- 10

-- 2. Add 50 vehicles (the VehicleId is shown at the end of each row; a motorcycle has no seating capacity)
insert into dbo.Vehicles
(RegistrationNumber, VehicleCategory, Make, Model, YearOfManufacture, SeatingCapacity, SaccoId, OperationalStatus)
values
-- Nairobi Express Matatu SACCO
('KXA 101A', 'Matatu', 'Toyota', 'Hiace', 2019, 14, 1, 'Active'), -- 1
('KXA 202B', 'Matatu', 'Nissan', 'Civilian', 2017, 33, 1, 'Active'), -- 2
('KXA 505E', 'Matatu', 'Toyota', 'Hiace', 2021, 14, 1, 'Active'), -- 3
('KXA 606F', 'Matatu', 'Isuzu', 'NQR', 2018, 33, 1, 'Active'), -- 4
('KXA 707G', 'Matatu', 'Nissan', 'Civilian', 2016, 29, 1, 'Active'), -- 5
-- Embakasi Commuter SACCO
('KXB 303C', 'Matatu', 'Isuzu', 'NQR', 2020, 51, 2, 'Active'), -- 6
('KXB 404D', 'Matatu', 'Toyota', 'Hiace', 2015, 14, 2, 'Active'), -- 7
('KXB 808H', 'Matatu', 'Toyota', 'Coaster', 2019, 30, 2, 'Active'), -- 8
('KXB 909J', 'Matatu', 'Isuzu', 'FRR', 2022, 51, 2, 'Active'), -- 9
('KXB 110K', 'Matatu', 'Nissan', 'Caravan', 2014, 14, 2, 'Active'), -- 10
-- Eastleigh Shuttle SACCO
('KXC 121A', 'Matatu', 'Isuzu', 'NQR', 2021, 33, 5, 'Active'), -- 11
('KXC 232B', 'Matatu', 'Toyota', 'Hiace', 2018, 14, 5, 'Active'), -- 12
('KXC 343C', 'Matatu', 'Mitsubishi', 'Rosa', 2017, 29, 5, 'Active'), -- 13
('KXC 454D', 'Matatu', 'Isuzu', 'FRR', 2023, 51, 5, 'Active'), -- 14
('KXC 565E', 'Matatu', 'Toyota', 'Coaster', 2016, 30, 5, 'Active'), -- 15
('KXC 676F', 'Matatu', 'Nissan', 'Caravan', 2020, 14, 5, 'Active'), -- 16
-- Ngong Road Matatu SACCO
('KXD 787G', 'Matatu', 'Isuzu', 'NQR', 2019, 33, 6, 'Active'), -- 17
('KXD 898H', 'Matatu', 'Toyota', 'Hiace', 2022, 14, 6, 'Active'), -- 18
('KXD 919J', 'Matatu', 'Nissan', 'Civilian', 2015, 29, 6, 'Active'), -- 19
('KXD 131K', 'Matatu', 'Mitsubishi', 'Rosa', 2018, 29, 6, 'Active'), -- 20
-- Kangemi Line SACCO
('KXE 242A', 'Matatu', 'Toyota', 'Hiace', 2020, 14, 7, 'Active'), -- 21
('KXE 353B', 'Matatu', 'Isuzu', 'NQR', 2017, 33, 7, 'Active'), -- 22
('KXE 464C', 'Matatu', 'Nissan', 'Caravan', 2021, 14, 7, 'Active'), -- 23
('KXE 575D', 'Matatu', 'Toyota', 'Hiace', 2012, 14, 7, 'Inactive'), -- 24
-- Westlands Metro SACCO
('KXF 686E', 'Matatu', 'Isuzu', 'FRR', 2022, 51, 8, 'Active'), -- 25
('KXF 797F', 'Matatu', 'Toyota', 'Coaster', 2021, 30, 8, 'Active'), -- 26
('KXF 818G', 'Matatu', 'Toyota', 'Hiace', 2019, 14, 8, 'Active'), -- 27
('KXF 929H', 'Matatu', 'Nissan', 'Civilian', 2023, 33, 8, 'Active'), -- 28
-- Kibera Boda Riders SACCO
('KMXA 111A', 'Motorcycle', 'Bajaj', 'Boxer', 2022, null, 3, 'Active'), -- 29
('KMXA 222B', 'Motorcycle', 'TVS', 'HLX', 2021, null, 3, 'Active'), -- 30
('KMXA 333C', 'Motorcycle', 'Honda', 'Ace', 2020, null, 3, 'Active'), -- 31
('KMXA 555E', 'Motorcycle', 'Bajaj', 'Boxer', 2023, null, 3, 'Active'), -- 32
('KMXA 666F', 'Motorcycle', 'Yamaha', 'Crux', 2022, null, 3, 'Active'), -- 33
('KMXA 777G', 'Motorcycle', 'TVS', 'HLX', 2024, null, 3, 'Active'), -- 34
('KMXA 888H', 'Motorcycle', 'Honda', 'Ace', 2021, null, 3, 'Active'), -- 35
-- Kasarani Boda SACCO
('KMXB 444D', 'Motorcycle', 'Bajaj', 'Boxer', 2016, null, 4, 'Inactive'), -- 36
('KMXB 555E', 'Motorcycle', 'TVS', 'HLX', 2017, null, 4, 'Inactive'), -- 37
-- Githurai Boda SACCO
('KMXC 101A', 'Motorcycle', 'Bajaj', 'Boxer', 2022, null, 9, 'Active'), -- 38
('KMXC 202B', 'Motorcycle', 'Bajaj', 'Platina', 2021, null, 9, 'Active'), -- 39
('KMXC 303C', 'Motorcycle', 'TVS', 'HLX', 2023, null, 9, 'Active'), -- 40
('KMXC 404D', 'Motorcycle', 'Honda', 'Ace', 2020, null, 9, 'Active'), -- 41
('KMXC 505E', 'Motorcycle', 'Yamaha', 'Crux', 2024, null, 9, 'Active'), -- 42
('KMXC 606F', 'Motorcycle', 'Bajaj', 'Boxer', 2022, null, 9, 'Active'), -- 43
('KMXC 707G', 'Motorcycle', 'TVS', 'HLX', 2015, null, 9, 'Inactive'), -- 44
-- Kawangware Boda Boda SACCO
('KMXD 111B', 'Motorcycle', 'Bajaj', 'Boxer', 2023, null, 10, 'Active'), -- 45
('KMXD 222C', 'Motorcycle', 'Honda', 'Ace', 2022, null, 10, 'Active'), -- 46
('KMXD 333D', 'Motorcycle', 'TVS', 'HLX', 2024, null, 10, 'Active'), -- 47
('KMXD 444E', 'Motorcycle', 'Bajaj', 'Platina', 2021, null, 10, 'Active'), -- 48
('KMXD 555F', 'Motorcycle', 'Yamaha', 'Crux', 2023, null, 10, 'Active'), -- 49
('KMXD 666G', 'Motorcycle', 'Bajaj', 'Boxer', 2022, null, 10, 'Active'); -- 50

-- 3. Add 50 crew members (VehicleId is null when the crew member is unassigned)
insert into dbo.CrewMembers
(FullName, NationalIdNumber, TelephoneNumber, CrewRole, SaccoId, VehicleId, EmploymentDate, OperationalStatus)
values
-- Nairobi Express Matatu SACCO
('Ahmed Yusuf Abdalla', '20000001', '0700000201', 'Driver', 1, 1, '2016-02-01', 'Active'), -- KXA 101A
('Amina Hassan Omar', '20000002', '0700000202', 'Conductor', 1, 1, '2018-06-15', 'Active'), -- KXA 101A
('Ibrahim Salim Mwinyi', '2000003', '0700000203', 'Driver', 1, 2, '2020-01-10', 'Active'), -- KXA 202B
('Zainab Rashid Bakari', '20000004', '0700000204', 'Conductor', 1, null, '2023-09-04', 'Active'), -- Unassigned
('Khalid Mohamed Shee', '20000012', '0700000212', 'Driver', 1, 3, '2021-05-17', 'Active'), -- KXA 505E
('Rehema Bakari Juma', '20000013', '0700000213', 'Conductor', 1, 3, '2022-01-24', 'Active'), -- KXA 505E
('Bashir Abdi Noor', '20000014', '+254700000214', 'Driver', 1, 4, '2019-07-08', 'Active'), -- KXA 606F
-- Embakasi Commuter SACCO
('Mariam Ali Mohamed', '20000005', '+254700000205', 'Driver', 2, 7, '2017-08-21', 'Active'), -- KXB 404D
('Abdulrahman Juma Kassim', '20000006', '0700000206', 'Conductor', 2, 7, '2019-03-11', 'Active'), -- KXB 404D
('Hamisi Athman Said', '20000007', '0700000207', 'Driver', 2, null, '2018-12-03', 'Inactive'), -- Unassigned
('Yusuf Hamza Kombo', '20000015', '0700000215', 'Driver', 2, 8, '2020-10-05', 'Active'), -- KXB 808H
('Mwanaisha Ali Bakari', '20000016', '0700000216', 'Conductor', 2, 8, '2021-03-29', 'Active'), -- KXB 808H
('Abubakar Salim Mazrui', '20000017', '0700000217', 'Driver', 2, 9, '2022-08-15', 'Active'), -- KXB 909J
('Hadija Mohamed Lali', '20000018', '0100000218', 'Driver', 2, 10, '2018-04-02', 'Active'), -- KXB 110K
('Idris Abdallah Mzee', '20000019', '0700000219', 'Conductor', 2, 10, '2019-11-11', 'Active'), -- KXB 110K
-- Kibera Boda Riders SACCO
('Mohamed Abdi Farah', '20000008', '0100000208', 'Rider', 3, 29, '2022-04-19', 'Active'), -- KMXA 111A
('Halima Noor Adan', '20000009', '0700000209', 'Rider', 3, 30, '2021-10-02', 'Active'), -- KMXA 222B
('Sa''id Omar Abdalla', '20000010', '0700000210', 'Rider', 3, null, '2024-02-26', 'Active'), -- Unassigned
('Khadija Salim Mbarak', '20000040', '0700000240', 'Rider', 3, 32, '2023-05-08', 'Active'), -- KMXA 555E
('Bilal Omar Farah', '20000041', '0700000241', 'Rider', 3, 33, '2022-11-21', 'Active'), -- KMXA 666F
('Sabra Ali Said', '20000042', '0700000242', 'Rider', 3, 35, '2021-12-06', 'Active'), -- KMXA 888H
-- Kasarani Boda SACCO
('Aisha Swaleh Mbarak', '20000011', '0700000211', 'Rider', 4, null, '2019-01-07', 'Inactive'), -- Unassigned
-- Eastleigh Shuttle SACCO
('Nuru Hassan Athumani', '20000020', '0700000220', 'Driver', 5, 11, '2021-06-14', 'Active'), -- KXC 121A
('Suleiman Rashid Omar', '20000021', '0700000221', 'Conductor', 5, 11, '2021-07-01', 'Active'), -- KXC 121A
('Asha Juma Mwinyi', '20000022', '0700000222', 'Driver', 5, 12, '2018-09-19', 'Active'), -- KXC 232B
('Ismail Farah Hirsi', '20000023', '+254700000223', 'Conductor', 5, 12, '2020-02-03', 'Active'), -- KXC 232B
('Safiya Abdi Gedi', '20000024', '0700000224', 'Driver', 5, 13, '2017-12-11', 'Active'), -- KXC 343C
('Hussein Kassim Mataka', '20000025', '0700000225', 'Conductor', 5, 13, '2019-05-27', 'Active'), -- KXC 343C
('Ruqiya Ahmed Dahir', '20000026', '0700000226', 'Conductor', 5, 14, '2023-04-10', 'Active'), -- KXC 454D
('Mustafa Bakari Chande', '20000027', '0700000227', 'Driver', 5, 16, '2020-08-24', 'Active'), -- KXC 676F
('Latifa Swaleh Ali', '20000028', '0700000228', 'Conductor', 5, 16, '2022-02-14', 'Active'), -- KXC 676F
('Abdirahman Osman Ali', '20000029', '0700000229', 'Driver', 5, null, '2024-03-18', 'Active'), -- Unassigned
-- Ngong Road Matatu SACCO
('Hawa Ibrahim Salat', '20000030', '0700000230', 'Driver', 6, 17, '2019-10-07', 'Active'), -- KXD 787G
('Twaha Said Mwalimu', '20000031', '0700000231', 'Conductor', 6, 17, '2020-06-22', 'Active'), -- KXD 787G
('Zuhura Athman Mohamed', '20000032', '0700000232', 'Driver', 6, 19, '2021-11-29', 'Active'), -- KXD 919J
('Jamal Abdalla Hemed', '20000033', '0700000233', 'Conductor', 6, null, '2019-02-18', 'Inactive'), -- Unassigned
-- Kangemi Line SACCO
('Nasra Omar Shariff', '20000034', '0700000234', 'Driver', 7, 21, '2016-05-09', 'Active'), -- KXE 242A
('Kassim Ali Mbwana', '20000035', '0700000235', 'Conductor', 7, 21, '2018-01-15', 'Active'), -- KXE 242A
('Salma Hussein Bashir', '20000036', '0100000236', 'Driver', 7, 22, '2022-09-12', 'Active'), -- KXE 353B
-- Westlands Metro SACCO
('Abdul-Aziz Hassan Noor', '20000037', '0700000237', 'Driver', 8, 25, '2020-04-20', 'Active'), -- KXF 686E
('Hafsa Abdi Maalim', '20000038', '0700000238', 'Conductor', 8, 25, '2021-01-11', 'Active'), -- KXF 686E
('Faisal Ahmed Abdi', '20000039', '0700000239', 'Driver', 8, 27, '2023-07-03', 'Active'), -- KXF 818G
-- Githurai Boda SACCO
('Anwar Abdallah Shee', '20000043', '0700000243', 'Rider', 9, 38, '2022-03-14', 'Active'), -- KMXC 101A
('Swaleh Bakari Ali', '20000044', '0700000244', 'Rider', 9, 39, '2021-08-30', 'Active'), -- KMXC 202B
('Rahma Juma Hassan', '20000045', '+254700000245', 'Rider', 9, 40, '2023-06-19', 'Active'), -- KMXC 303C
('Saida Omar Athman', '20000046', '0700000246', 'Rider', 9, 41, '2020-09-07', 'Active'), -- KMXC 404D
('Hamza Yusuf Bwanaheri', '20000047', '0700000247', 'Rider', 9, 42, '2024-01-22', 'Active'), -- KMXC 505E
('Rashid Mohamed Kibwana', '20000048', '0700000248', 'Rider', 9, null, '2024-07-15', 'Active'), -- Unassigned
-- Kawangware Boda Boda SACCO
('Sumaya Hamisi Juma', '20000049', '0700000249', 'Rider', 10, 45, '2022-10-10', 'Active'), -- KMXD 111B
('Mwanahawa Said Omar', '20000050', '0100000250', 'Rider', 10, 46, '2023-02-27', 'Active'); -- KMXD 222C

-- Get the records stored in each table
select * from Saccos;
select * from Vehicles;
select * from CrewMembers;
