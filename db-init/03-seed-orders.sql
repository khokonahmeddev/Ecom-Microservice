-- Seed Orders data
USE `orders_db`;

INSERT INTO `Orders` (`InvoiceNumber`, `GrandTotal`, `ProductId`, `CustomerId`, `OrderStatus`, `CreatedAt`)
VALUES
  ('INV-001', 99.99, 1, 1, 1, NOW()),
  ('INV-002', 149.50, 2, 2, 1, NOW()),
  ('INV-003', 75.00, 3, 1, 0, NOW()),
  ('INV-004', 299.99, 1, 3, 1, NOW()),
  ('INV-005', 125.75, 2, 2, 0, NOW());
