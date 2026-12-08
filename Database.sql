USE Restaurant_DB;;
GO

CREATE TABLE FoodItems
(
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL UNIQUE,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_FoodItems_ItemName CHECK (LEN(LTRIM(RTRIM(ItemName))) > 0),
    CONSTRAINT CK_FoodItems_Category CHECK (LEN(Category) > 0),
    CONSTRAINT CK_FoodItems_Price CHECK (Price > 0)
);
GO

INSERT INTO FoodItems (ItemName, Category, Price, IsAvailable) VALUES
(N'Chicken Burger', N'Main', 12.50, 1),
(N'Fresh Lemonade', N'Drinks', 4.25, 1),
(N'Chocolate Cake', N'Dessert', 6.00, 1),
(N'Garden Salad', N'Appetizer', 5.75, 1),
(N'Grilled Pasta', N'Main', 10.00, 1);
GO
