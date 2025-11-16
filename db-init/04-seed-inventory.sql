-- Seed Inventory data
USE `inventory_db`;

INSERT INTO `inventory_item` (`product_id`, `quantity`, `created_at`)
VALUES
  (1, 50, NOW()),
  (2, 30, NOW()),
  (3, 100, NOW()),
  (4, 15, NOW()),
  (5, 75, NOW());
