-- Counter sales may be made for a walk-in without a registered Customer.
ALTER TABLE dbo.Sales ALTER COLUMN CustomerId int NULL;
