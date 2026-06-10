$connectionString = "Server=.;Database=BookingKhachSan;Trusted_Connection=True;TrustServerCertificate=True;"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$connection.Open()

$sql = @"
-- Insert Standard room types for hotels that don't have any room types
INSERT INTO RoomTypes (HotelId, TypeName, Description, Capacity, BedCount, BedType, RoomSize, Price, WeekendPrice, MaxAdults, MaxChildren)
SELECT HotelId, N'Standard', N'Phòng tiêu chuẩn', 2, 1, 'Double', 25, 800000, 960000, 2, 1
FROM Hotels h
WHERE NOT EXISTS (SELECT 1 FROM RoomTypes rt WHERE rt.HotelId = h.HotelId);

-- Insert Deluxe room types for 4+ star hotels that don't have Deluxe room types
INSERT INTO RoomTypes (HotelId, TypeName, Description, Capacity, BedCount, BedType, RoomSize, Price, WeekendPrice, MaxAdults, MaxChildren)
SELECT HotelId, N'Deluxe', N'Phòng cao cấp', 2, 1, 'King', 35, 1200000, 1440000, 2, 1
FROM Hotels h
WHERE h.StarRating >= 4 
  AND NOT EXISTS (SELECT 1 FROM RoomTypes rt WHERE rt.HotelId = h.HotelId AND rt.TypeName = 'Deluxe');

-- Insert rooms for room types that have no rooms
INSERT INTO Rooms (HotelId, RoomTypeId, RoomNumber, FloorNumber, Status, IsActive)
SELECT rt.HotelId, rt.RoomTypeId, CAST(rt.RoomTypeId AS NVARCHAR) + '01', 1, 'Available', 1
FROM RoomTypes rt
WHERE NOT EXISTS (SELECT 1 FROM Rooms r WHERE r.RoomTypeId = rt.RoomTypeId);

INSERT INTO Rooms (HotelId, RoomTypeId, RoomNumber, FloorNumber, Status, IsActive)
SELECT rt.HotelId, rt.RoomTypeId, CAST(rt.RoomTypeId AS NVARCHAR) + '02', 1, 'Available', 1
FROM RoomTypes rt
WHERE NOT EXISTS (SELECT 1 FROM Rooms r WHERE r.RoomTypeId = rt.RoomTypeId AND r.RoomNumber LIKE '%02');
"@

$command = $connection.CreateCommand()
$command.CommandText = $sql
$rows = $command.ExecuteNonQuery()
Write-Output "Successfully updated database. Affected rows: $rows"
$connection.Close()
