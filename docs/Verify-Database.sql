-- Run in pgAdmin Query Tool for qtkd_db, not course_th3_db.
SELECT current_database();
SELECT * FROM public."__EFMigrationsHistory" ORDER BY "MigrationId";
SELECT * FROM public."Customers" ORDER BY "Id";
SELECT c."Id", c."ContractNo", c."CustomerId", u."Name" AS "CustomerName",
       c."StartDate", c."EndDate", c."Status"
FROM public."Contracts" c JOIN public."Customers" u ON c."CustomerId" = u."Id"
ORDER BY c."Id";
SELECT p."Id", p."Name", p."EffectiveDate", i."ServiceCode", i."UnitPrice"
FROM public."PriceLists" p JOIN public."PriceItems" i ON p."Id" = i."PriceListId"
ORDER BY p."Id", i."Id";

-- Primary and foreign key constraints, including referenced tables.
SELECT conrelid::regclass AS table_name, conname AS constraint_name,
       CASE contype WHEN 'p' THEN 'PRIMARY KEY' WHEN 'f' THEN 'FOREIGN KEY' END AS kind,
       pg_get_constraintdef(oid) AS definition
FROM pg_constraint
WHERE contype IN ('p', 'f') AND connamespace = 'public'::regnamespace
  AND conrelid IN ('public."Customers"'::regclass, 'public."Contracts"'::regclass,
                   'public."PriceLists"'::regclass, 'public."PriceItems"'::regclass)
ORDER BY 1, 3;
