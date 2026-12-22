-- ============================================================
-- اختبارات قاعدة البيانات لمشروع DyeHouseInventory
-- شغّله في SSMS على قاعدة تجريبية. كل شيء يتم داخل Transaction ويتراجع في النهاية.
-- النتيجة: PASS / FAIL لكل اختبار.
-- ============================================================
USE DyeHouseInventoryDB;
GO
SET NOCOUNT ON;

DECLARE @results TABLE (TestName NVARCHAR(200), Result NVARCHAR(10), Details NVARCHAR(400));

BEGIN TRAN;

-- T1: كل الجداول والأعمدة اللي البرنامج بيستخدمها موجودة
INSERT @results SELECT 'T1 Customers table exists',
    CASE WHEN OBJECT_ID('dbo.Customers','U') IS NOT NULL THEN 'PASS' ELSE 'FAIL' END,
    'شغّل Migration_001_Customers.sql لو FAIL';
INSERT @results SELECT 'T2 IssueHeaders.CustomerID exists',
    CASE WHEN COL_LENGTH('dbo.IssueHeaders','CustomerID') IS NOT NULL THEN 'PASS' ELSE 'FAIL' END,
    'IssueForm بيحفظ في CustomerID';
INSERT @results SELECT 'T3 vw_StockBalance exists',
    CASE WHEN OBJECT_ID('dbo.vw_StockBalance','V') IS NOT NULL THEN 'PASS' ELSE 'FAIL' END, '';

IF OBJECT_ID('dbo.Customers','U') IS NOT NULL AND COL_LENGTH('dbo.IssueHeaders','CustomerID') IS NOT NULL
BEGIN
    DECLARE @w INT, @item INT, @cust INT, @r INT, @i INT, @bal DECIMAL(18,3);

    INSERT Warehouses (WarehouseName) VALUES (N'مخزن اختبار');
    SET @w = SCOPE_IDENTITY();
    INSERT Items (WarehouseID, ItemCode, ItemName, Unit) VALUES (@w, 'TST-1', N'صنف اختبار', 'KG');
    SET @item = SCOPE_IDENTITY();
    INSERT Customers (CustomerName, Phone) VALUES (N'عميل اختبار', NULL);
    SET @cust = SCOPE_IDENTITY();

    -- T4: وارد 100 ثم صرف 30 => الرصيد 70
    INSERT ReceiptHeaders (ReceiptNumber, ReceiptDate, WarehouseID) VALUES ('TST-R1', '2026-12-16', @w);
    SET @r = SCOPE_IDENTITY();
    INSERT ReceiptDetails (ReceiptID, ItemID, Quantity) VALUES (@r, @item, 100);

    INSERT IssueHeaders (IssueNumber, IssueDate, WarehouseID, CustomerID) VALUES ('TST-I1', '2026-12-16', @w, @cust);
    SET @i = SCOPE_IDENTITY();
    INSERT IssueDetails (IssueID, ItemID, Quantity) VALUES (@i, @item, 30);

    SELECT @bal = CurrentBalance FROM vw_StockBalance WHERE ItemID = @item;
    INSERT @results SELECT 'T4 balance = received - issued',
        CASE WHEN @bal = 70 THEN 'PASS' ELSE 'FAIL' END, 'الرصيد الفعلي: ' + CAST(@bal AS NVARCHAR(30));

    -- T5: رقم إذن مكرر لازم يترفض
    BEGIN TRY
        INSERT ReceiptHeaders (ReceiptNumber, ReceiptDate, WarehouseID) VALUES ('TST-R1', '2026-12-16', @w);
        INSERT @results SELECT 'T5 duplicate receipt number rejected', 'FAIL', 'اتقبل رقم مكرر';
    END TRY
    BEGIN CATCH
        INSERT @results SELECT 'T5 duplicate receipt number rejected', 'PASS', '';
    END CATCH;

    -- T6: كمية صفر أو سالبة لازم تترفض
    BEGIN TRY
        INSERT ReceiptDetails (ReceiptID, ItemID, Quantity) VALUES (@r, @item, 0);
        INSERT @results SELECT 'T6 zero quantity rejected', 'FAIL', 'اتقبلت كمية صفر';
    END TRY
    BEGIN CATCH
        INSERT @results SELECT 'T6 zero quantity rejected', 'PASS', '';
    END CATCH;

    -- T7: وحدة غير KG/Meter لازم تترفض
    BEGIN TRY
        INSERT Items (WarehouseID, ItemCode, ItemName, Unit) VALUES (@w, 'TST-2', N'x', 'Liter');
        INSERT @results SELECT 'T7 invalid unit rejected', 'FAIL', 'اتقبلت وحدة غلط';
    END TRY
    BEGIN CATCH
        INSERT @results SELECT 'T7 invalid unit rejected', 'PASS', '';
    END CATCH;

    -- T8: حذف عميل عليه إذن صرف لازم يترفض (FK)
    BEGIN TRY
        DELETE Customers WHERE CustomerID = @cust;
        INSERT @results SELECT 'T8 delete customer with issues blocked', 'FAIL', 'اتحذف عميل مرتبط بإذن';
    END TRY
    BEGIN CATCH
        INSERT @results SELECT 'T8 delete customer with issues blocked', 'PASS', '';
    END CATCH;

    -- T9: لو حذفنا إذن الوارد (الكود القديم كان بيسمح) الرصيد هيبقى سالب -> دي الحالة اللي الكود الجديد بيمنعها
    DELETE ReceiptDetails WHERE ReceiptID = @r;
    DELETE ReceiptHeaders WHERE ReceiptID = @r;
    SELECT @bal = CurrentBalance FROM vw_StockBalance WHERE ItemID = @item;
    INSERT @results SELECT 'T9 (info) negative balance possible at DB level',
        CASE WHEN @bal < 0 THEN 'INFO' ELSE 'PASS' END,
        'الرصيد بعد حذف الوارد = ' + CAST(@bal AS NVARCHAR(30)) + ' ؛ الحماية موجودة في الكود الجديد (CheckStockAfterReceiptChange)';
END

SELECT * FROM @results;

ROLLBACK TRAN;
GO
