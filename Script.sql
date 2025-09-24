CREATE DATABASE SisAnalisisVentas;

USE SisAnalisisVentas;

CREATE TABLE customers (
    CustomerID INT PRIMARY KEY,
    FirstName VARCHAR(255),
    LastName VARCHAR(255),
    Email VARCHAR(255),
    Phone VARCHAR(255),
    City VARCHAR(255),
    Country VARCHAR(255)
);

CREATE TABLE products (
    ProductID INT PRIMARY KEY,
    ProductName VARCHAR(255),
    Category VARCHAR(255),
    Price DECIMAL(10, 2),
    Stock INT
);

CREATE TABLE orders (
    OrderID INT PRIMARY KEY,
    CustomerID INT,
    OrderDate DATE,
    Status VARCHAR(50),
    FOREIGN KEY (CustomerID) REFERENCES customers(CustomerID)
);

CREATE TABLE order_details (
    OrderID INT,
    ProductID INT,
    Quantity INT,
    TotalPrice DECIMAL(10, 2),
    PRIMARY KEY (OrderID, ProductID),
    FOREIGN KEY (OrderID) REFERENCES orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES products(ProductID)
);

select * from customers


CREATE TABLE data_sources (
    SourceID INT PRIMARY KEY IDENTITY(1,1),
    FileName VARCHAR(255) NOT NULL,
    FileType VARCHAR(50) NOT NULL,  
    FilePath VARCHAR(500),          
    LoadDate DATETIME DEFAULT GETDATE(),
    Description VARCHAR(255) NULL
)

ALTER TABLE customers
ADD SourceID INT NULL,
    CONSTRAINT FK_Customers_DataSources FOREIGN KEY (SourceID)
        REFERENCES data_sources(SourceID);

ALTER TABLE products
ADD SourceID INT NULL,
    CONSTRAINT FK_Products_DataSources FOREIGN KEY (SourceID)
        REFERENCES data_sources(SourceID);

ALTER TABLE orders
ADD SourceID INT NULL,
    CONSTRAINT FK_Orders_DataSources FOREIGN KEY (SourceID)
        REFERENCES data_sources(SourceID);

ALTER TABLE order_details
ADD SourceID INT NULL,
    CONSTRAINT FK_OrderDetails_DataSources FOREIGN KEY (SourceID)
        REFERENCES data_sources(SourceID);

