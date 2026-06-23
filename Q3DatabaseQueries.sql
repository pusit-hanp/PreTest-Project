-- Q3.1: Average Order Value for John Smith
SELECT AVG(OrderTotal) AS AverageOrderValue
FROM (
    SELECT SUM(od.Quantity * od.UnitPrice) AS OrderTotal
    FROM tbOrder o
    JOIN tbOrderDetail od ON o.Id = od.OrderId
    JOIN tbCustomer c ON o.CustomerId = c.Id
    WHERE c.Name = 'John Smith'
    GROUP BY o.Id
) AS OrderSummary;

-- Q3.2: Total Sales per Product
SELECT 
    p.Name, 
    COALESCE(SUM(od.Quantity * od.UnitPrice), 0) AS TotalSales
FROM tbProduct p
LEFT JOIN tbOrderDetail od ON p.Id = od.ProductId
GROUP BY p.Name;

-- Q3.3: Customers who purchased 'Oculus Rift'
SELECT DISTINCT 
    c.Name
FROM tbCustomer c
JOIN tbOrder o ON c.Id = o.CustomerId
JOIN tbOrderDetail od ON o.Id = od.OrderId
JOIN tbProduct p ON od.ProductId = p.Id
WHERE p.Name = 'Oculus Rift';