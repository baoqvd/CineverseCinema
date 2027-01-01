-- ============================================================================
-- CinemaManageDB - SQLite Schema (19 bảng)
-- Khi đổi cấu trúc bảng, tăng DatabaseHelper.SchemaVersion để máy đang có bản cũ tự tạo lại dữ liệu.
-- ============================================================================
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT    NOT NULL UNIQUE,
    Password     TEXT    NOT NULL,
    FullName     TEXT    NOT NULL,
    Email        TEXT    NULL,
    Phone        TEXT    NULL,
    Role         TEXT    NOT NULL DEFAULT 'Customer' CHECK (Role IN ('Admin', 'Staff', 'Customer')),
    IsActive     INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CreatedAt    TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),
    LastLoginAt  TEXT    NULL
);

CREATE TABLE IF NOT EXISTS Customers (
    CustomerId    INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId        INTEGER NULL UNIQUE REFERENCES Users(UserId) ON DELETE SET NULL,
    FullName      TEXT    NOT NULL,
    Phone         TEXT    NOT NULL UNIQUE,
    Email         TEXT    NULL,
    DateOfBirth   TEXT    NULL,
    LoyaltyPoints INTEGER NOT NULL DEFAULT 0 CHECK (LoyaltyPoints >= 0),
    TotalSpent    NUMERIC NOT NULL DEFAULT 0 CHECK (TotalSpent >= 0),
    Tier          TEXT    NOT NULL DEFAULT 'Member' CHECK (Tier IN ('Member', 'Silver', 'Gold', 'Platinum')),
    CreatedAt     TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE TABLE IF NOT EXISTS Genres (
    GenreId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name    TEXT    NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Movies (
    MovieId         INTEGER PRIMARY KEY AUTOINCREMENT,
    Title           TEXT    NOT NULL,
    OriginalTitle   TEXT    NULL,
    Director        TEXT    NULL,
    Cast            TEXT    NULL,
    DurationMinutes INTEGER NOT NULL CHECK (DurationMinutes > 0),
    ReleaseDate     TEXT    NOT NULL,
    EndDate         TEXT    NULL,
    AgeRating       TEXT    NOT NULL DEFAULT 'P' CHECK (AgeRating IN ('P', 'K', 'T13', 'T16', 'T18')),
    Language        TEXT    NOT NULL DEFAULT 'Phụ đề Tiếng Việt',
    Description     TEXT    NULL,
    PosterPath      TEXT    NULL,
    TrailerUrl      TEXT    NULL,
    Status          TEXT    NOT NULL DEFAULT 'NowShowing' CHECK (Status IN ('ComingSoon', 'NowShowing', 'Ended')),
    CreatedAt       TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE TABLE IF NOT EXISTS MovieGenres (
    MovieId INTEGER NOT NULL REFERENCES Movies(MovieId) ON DELETE CASCADE,
    GenreId INTEGER NOT NULL REFERENCES Genres(GenreId) ON DELETE CASCADE,
    PRIMARY KEY (MovieId, GenreId)
);

CREATE TABLE IF NOT EXISTS Rooms (
    RoomId             INTEGER PRIMARY KEY AUTOINCREMENT,
    Name               TEXT    NOT NULL UNIQUE,
    RoomType           TEXT    NOT NULL DEFAULT 'Standard2D' CHECK (RoomType IN ('Standard2D', 'Standard3D', 'IMAX', 'VIP')),
    TotalRows          INTEGER NOT NULL CHECK (TotalRows > 0),
    TotalCols          INTEGER NOT NULL CHECK (TotalCols > 0),
    BasePriceSurcharge NUMERIC NOT NULL DEFAULT 0 CHECK (BasePriceSurcharge >= 0),
    IsActive           INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CreatedAt          TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE TABLE IF NOT EXISTS Seats (
    SeatId          INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomId          INTEGER NOT NULL REFERENCES Rooms(RoomId) ON DELETE CASCADE,
    RowLabel        TEXT    NOT NULL,
    SeatNumber      INTEGER NOT NULL CHECK (SeatNumber > 0),
    SeatCode        TEXT    NOT NULL,
    SeatType        TEXT    NOT NULL DEFAULT 'Standard' CHECK (SeatType IN ('Standard', 'VIP', 'Couple')),
    PriceMultiplier NUMERIC NOT NULL DEFAULT 1.00 CHECK (PriceMultiplier > 0),
    RowIndex        INTEGER NOT NULL CHECK (RowIndex >= 0),
    ColIndex        INTEGER NOT NULL CHECK (ColIndex >= 0),
    IsActive        INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    UNIQUE (RoomId, SeatCode),
    UNIQUE (RoomId, RowIndex, ColIndex)
);

CREATE TABLE IF NOT EXISTS Showtimes (
    ShowtimeId      INTEGER PRIMARY KEY AUTOINCREMENT,
    MovieId         INTEGER NOT NULL REFERENCES Movies(MovieId) ON DELETE RESTRICT,
    RoomId          INTEGER NOT NULL REFERENCES Rooms(RoomId) ON DELETE RESTRICT,
    StartTime       TEXT    NOT NULL,
    EndTime         TEXT    NOT NULL,
    BaseTicketPrice NUMERIC NOT NULL CHECK (BaseTicketPrice >= 0),
    Format          TEXT    NOT NULL DEFAULT '2D Phụ đề',
    Status          TEXT    NOT NULL DEFAULT 'OpenForSale' CHECK (Status IN ('Scheduled', 'OpenForSale', 'Completed', 'Cancelled')),
    CreatedByUserId INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE RESTRICT,
    CreatedAt       TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

-- Bảng giá gốc theo loại ngày và khung giờ. Giờ lưu dạng HH:mm, cuối ngày là 24:00.
CREATE TABLE IF NOT EXISTS PriceRules (
    PriceRuleId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL UNIQUE,
    DayType     TEXT    NOT NULL CHECK (DayType IN ('Weekday', 'Weekend', 'Holiday')),
    StartTime   TEXT    NOT NULL,
    EndTime     TEXT    NOT NULL,
    BasePrice   NUMERIC NOT NULL CHECK (BasePrice >= 0),
    IsActive    INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CHECK (StartTime < EndTime)
);

-- Ngày lễ do rạp tự khai báo, dùng để áp khung giá Holiday.
CREATE TABLE IF NOT EXISTS Holidays (
    HolidayDate TEXT NOT NULL PRIMARY KEY,
    Name        TEXT NOT NULL
);

-- Ghế đang được giữ tạm trong lúc khách thanh toán.
CREATE TABLE IF NOT EXISTS SeatHolds (
    ShowtimeId INTEGER NOT NULL REFERENCES Showtimes(ShowtimeId) ON DELETE CASCADE,
    SeatId     INTEGER NOT NULL REFERENCES Seats(SeatId) ON DELETE CASCADE,
    HolderKey  TEXT    NOT NULL,
    ExpiresAt  TEXT    NOT NULL,
    PRIMARY KEY (ShowtimeId, SeatId)
);

CREATE TABLE IF NOT EXISTS Vouchers (
    VoucherId         INTEGER PRIMARY KEY AUTOINCREMENT,
    Code              TEXT    NOT NULL COLLATE NOCASE UNIQUE,
    Name              TEXT    NOT NULL,
    DiscountType      TEXT    NOT NULL CHECK (DiscountType IN ('Percent', 'Amount')),
    DiscountValue     NUMERIC NOT NULL CHECK (DiscountValue > 0),
    MaxDiscountAmount NUMERIC NULL CHECK (MaxDiscountAmount IS NULL OR MaxDiscountAmount > 0),
    MinOrderAmount    NUMERIC NOT NULL DEFAULT 0 CHECK (MinOrderAmount >= 0),
    StartDate         TEXT    NOT NULL,
    EndDate           TEXT    NOT NULL,
    UsageLimit        INTEGER NULL CHECK (UsageLimit IS NULL OR UsageLimit > 0),
    Channel           TEXT    NOT NULL DEFAULT 'All' CHECK (Channel IN ('All', 'Counter', 'SelfService')),
    IsActive          INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    OwnerCustomerId   INTEGER NULL REFERENCES Customers(CustomerId) ON DELETE CASCADE,
    CHECK (EndDate >= StartDate),
    CHECK (DiscountType = 'Amount' OR DiscountValue <= 100)
);

CREATE TABLE IF NOT EXISTS Products (
    ProductId   INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL UNIQUE,
    Category    TEXT    NOT NULL CHECK (Category IN ('Combo', 'Popcorn', 'Drink', 'Snack')),
    Description TEXT    NULL,
    Price       NUMERIC NOT NULL CHECK (Price > 0),
    ImagePath   TEXT    NULL,
    IsActive    INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

-- SubTotalAmount là tiền vé sau khi giảm theo đối tượng.
-- Đơn chỉ mua bắp nước thì TotalTickets = 0 và không có dòng nào trong Tickets.
-- TotalAmount = SubTotalAmount + ProductAmount - VoucherDiscountAmount - DiscountAmount (điểm thưởng).
CREATE TABLE IF NOT EXISTS Orders (
    OrderId        INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderCode      TEXT    NOT NULL UNIQUE,
    StaffUserId    INTEGER NULL REFERENCES Users(UserId) ON DELETE RESTRICT,
    CustomerId     INTEGER NULL REFERENCES Customers(CustomerId) ON DELETE SET NULL,
    BookingChannel TEXT    NOT NULL DEFAULT 'Counter' CHECK (BookingChannel IN ('Counter', 'SelfService')),
    TotalTickets   INTEGER NOT NULL CHECK (TotalTickets >= 0),
    SubTotalAmount NUMERIC NOT NULL CHECK (SubTotalAmount >= 0),
    PointsUsed     INTEGER NOT NULL DEFAULT 0 CHECK (PointsUsed >= 0),
    DiscountAmount NUMERIC NOT NULL DEFAULT 0 CHECK (DiscountAmount >= 0),
    ProductAmount  NUMERIC NOT NULL DEFAULT 0 CHECK (ProductAmount >= 0),
    VoucherId      INTEGER NULL REFERENCES Vouchers(VoucherId) ON DELETE RESTRICT,
    VoucherDiscountAmount NUMERIC NOT NULL DEFAULT 0 CHECK (VoucherDiscountAmount >= 0),
    TotalAmount    NUMERIC NOT NULL CHECK (TotalAmount >= 0),
    EarnedPoints   INTEGER NOT NULL DEFAULT 0 CHECK (EarnedPoints >= 0),
    PaymentMethod  TEXT    NOT NULL DEFAULT 'Cash' CHECK (PaymentMethod IN ('Cash', 'BankTransfer', 'Card', 'EWallet')),
    CashReceived   NUMERIC NOT NULL DEFAULT 0 CHECK (CashReceived >= 0),
    ChangeAmount   NUMERIC NOT NULL DEFAULT 0 CHECK (ChangeAmount >= 0),
    Status         TEXT    NOT NULL DEFAULT 'Paid' CHECK (Status IN ('Paid', 'Cancelled', 'PartiallyRefunded')),
    Note           TEXT    NULL,
    CreatedAt      TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),
    PaidAt         TEXT    NULL
);

CREATE TABLE IF NOT EXISTS Tickets (
    TicketId          INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketCode        TEXT    NOT NULL UNIQUE,
    OrderId           INTEGER NOT NULL REFERENCES Orders(OrderId) ON DELETE CASCADE,
    ShowtimeId        INTEGER NOT NULL REFERENCES Showtimes(ShowtimeId) ON DELETE RESTRICT,
    SeatId            INTEGER NOT NULL REFERENCES Seats(SeatId) ON DELETE RESTRICT,
    TicketType        TEXT    NOT NULL DEFAULT 'Adult' CHECK (TicketType IN ('Adult', 'Child', 'Senior', 'Disabled', 'SevereDisabled')),
    UnitPrice         NUMERIC NOT NULL CHECK (UnitPrice >= 0),
    Status            TEXT    NOT NULL DEFAULT 'Booked' CHECK (Status IN ('Booked', 'CheckedIn', 'Cancelled')),
    CheckedInAt       TEXT    NULL,
    CheckedInByUserId INTEGER NULL REFERENCES Users(UserId) ON DELETE RESTRICT
);

-- Bắp nước đi kèm hóa đơn, lưu lại giá tại lúc bán.
CREATE TABLE IF NOT EXISTS OrderItems (
    OrderItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId     INTEGER NOT NULL REFERENCES Orders(OrderId) ON DELETE CASCADE,
    ProductId   INTEGER NOT NULL REFERENCES Products(ProductId) ON DELETE RESTRICT,
    Quantity    INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice   NUMERIC NOT NULL CHECK (UnitPrice >= 0),
    IsGift      INTEGER NOT NULL DEFAULT 0 CHECK (IsGift IN (0, 1)),
    UNIQUE (OrderId, ProductId, IsGift)
);

-- Mỗi vé hủy có một dòng. Khách nhận về Amount - PointsDebtAmount.
CREATE TABLE IF NOT EXISTS Refunds (
    RefundId         INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId          INTEGER NOT NULL REFERENCES Orders(OrderId) ON DELETE RESTRICT,
    TicketId         INTEGER NOT NULL UNIQUE REFERENCES Tickets(TicketId) ON DELETE RESTRICT,
    Amount           NUMERIC NOT NULL CHECK (Amount >= 0),
    PointsReturned   INTEGER NOT NULL DEFAULT 0 CHECK (PointsReturned >= 0),
    PointsRevoked    INTEGER NOT NULL DEFAULT 0 CHECK (PointsRevoked >= 0),
    PointsDebtAmount NUMERIC NOT NULL DEFAULT 0 CHECK (PointsDebtAmount >= 0),
    RefundMethod     TEXT    NOT NULL CHECK (RefundMethod IN ('Cash', 'BankTransfer', 'Card', 'EWallet')),
    Reason           TEXT    NOT NULL CHECK (Reason IN ('CustomerCancel', 'CounterCancel', 'ShowtimeCancelled')),
    CreatedByUserId  INTEGER NULL REFERENCES Users(UserId) ON DELETE SET NULL,
    CreatedAt        TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),
    PaidOutAt        TEXT    NULL, -- Chỉ dùng cho hoàn tiền mặt. NULL là khách chưa đến quầy nhận tiền.
    PaidOutByUserId  INTEGER NULL REFERENCES Users(UserId) ON DELETE SET NULL
);

-- Ca làm việc của nhân viên quầy. ClosedAt là NULL khi ca đang mở.
CREATE TABLE IF NOT EXISTS CashHandovers (
    ShiftId     INTEGER PRIMARY KEY AUTOINCREMENT,
    StaffUserId INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE RESTRICT,
    OpenedAt    TEXT    NOT NULL,
    ClosedAt    TEXT    NULL,
    OpeningCash NUMERIC NOT NULL CHECK (OpeningCash >= 0),
    CashSales   NUMERIC NULL,
    CashRefunds NUMERIC NULL,
    CountedCash NUMERIC NULL CHECK (CountedCash >= 0),
    Note        TEXT    NULL
);

CREATE TABLE IF NOT EXISTS PasswordResetOtps (
    OtpId     INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId    INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
    CodeHash  TEXT    NOT NULL,
    ExpiresAt TEXT    NOT NULL,
    Attempts  INTEGER NOT NULL DEFAULT 0,
    UsedAt    TEXT    NULL,
    CreatedAt TEXT    NOT NULL
);

-- Các ô trên vòng quay may mắn. Weight càng lớn càng dễ trúng.
CREATE TABLE IF NOT EXISTS LuckyPrizes (
    PrizeId           INTEGER PRIMARY KEY AUTOINCREMENT,
    Name              TEXT    NOT NULL UNIQUE,
    Kind              TEXT    NOT NULL CHECK (Kind IN ('Voucher', 'Product', 'None')),
    ProductId         INTEGER NULL REFERENCES Products(ProductId) ON DELETE CASCADE,
    DiscountType      TEXT    NULL CHECK (DiscountType IS NULL OR DiscountType IN ('Percent', 'Amount')),
    DiscountValue     NUMERIC NOT NULL DEFAULT 0 CHECK (DiscountValue >= 0),
    MaxDiscountAmount NUMERIC NULL,
    MinOrderAmount    NUMERIC NOT NULL DEFAULT 0 CHECK (MinOrderAmount >= 0),
    Weight            INTEGER NOT NULL CHECK (Weight BETWEEN 1 AND 1000),
    IsActive          INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CHECK (Kind != 'Product' OR ProductId IS NOT NULL),
    CHECK (Kind != 'Voucher' OR (DiscountType IS NOT NULL AND DiscountValue > 0))
);

-- Mỗi hóa đơn chỉ quay được một lần
CREATE TABLE IF NOT EXISTS LuckySpins (
    SpinId    INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId   INTEGER NOT NULL UNIQUE REFERENCES Orders(OrderId) ON DELETE CASCADE,
    PrizeName TEXT    NOT NULL,
    Kind      TEXT    NOT NULL,
    VoucherId INTEGER NULL REFERENCES Vouchers(VoucherId) ON DELETE SET NULL,
    SpunAt    TEXT    NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS UX_Users_Username_NoCase
    ON Users(Username COLLATE NOCASE);

CREATE UNIQUE INDEX IF NOT EXISTS UX_Tickets_ActiveSeat
    ON Tickets(ShowtimeId, SeatId)
    WHERE Status IN ('Booked', 'CheckedIn');

CREATE UNIQUE INDEX IF NOT EXISTS UX_CashHandovers_OpenShift
    ON CashHandovers(StaffUserId)
    WHERE ClosedAt IS NULL;
