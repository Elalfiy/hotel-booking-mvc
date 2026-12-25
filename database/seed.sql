IF NOT EXISTS (SELECT 1 FROM rooms)
BEGIN
INSERT INTO rooms (RoomNumber, Type, Price) VALUES
(N'101', N'Single', 900), (N'102', N'Double', 1400), (N'201', N'Double', 1500), (N'301', N'Suite', 3000);
INSERT INTO customers (Name, Phone) VALUES
(N'Youssef Elalfy', 1000000000), (N'Test Guest 1', 1000000001), (N'Test Guest 2', 1000000002);
INSERT INTO bookings (CheckInDate, CheckOutDate, RoomId, CustomerId) VALUES
('2026-02-01', '2026-02-04', 1, 1),
('2026-02-03', '2026-02-06', 2, 2),
('2026-02-10', '2026-02-12', 4, 3);
END
