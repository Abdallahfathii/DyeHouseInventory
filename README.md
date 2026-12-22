# DyeHouseInventory | نظام إدارة مخازن المصبغة

تطبيق مكتبي لإدارة مخازن المصبغة ومتابعة حركة الأصناف، تم تطويره باستخدام **C# Windows Forms** و **.NET Framework 4.8**، مع **Microsoft SQL Server** و **ADO.NET**، وطباعة التقارير باستخدام **SAP Crystal Reports**.

## مميزات النظام

- إدارة المخازن والأصناف.
- إدارة الموردين والعملاء.
- تسجيل أذون التوريد (الوارد) وتفاصيل الأصناف والكميات.
- تسجيل أذون الصرف (المنصرف) مع التحقق من الرصيد المتاح.
- البحث عن الأذون السابقة وتعديلها وحذفها وفق قواعد التحقق الموجودة في التطبيق.
- عرض أرصدة الأصناف حسب المخزن؛ الرصيد = إجمالي الوارد − إجمالي المنصرف.
- دعم وحدتي القياس KG و Meter.
- طباعة تقارير أذون التوريد والصرف وأرصدة المخازن.

## التقنيات

| التقنية | الاستخدام |
|---|---|
| C# | لغة البرمجة |
| Windows Forms | واجهة المستخدم |
| .NET Framework 4.8 | إطار العمل |
| SQL Server | قاعدة البيانات |
| ADO.NET | الاتصال بقاعدة البيانات |
| Crystal Reports | التقارير والطباعة |
| Visual Studio 2022 | بيئة التطوير |

## الشاشات

- MainForm — القائمة الرئيسية.
- WarehousesForm — إدارة المخازن.
- ItemsForm — إدارة الأصناف.
- SuppliersForm — إدارة الموردين.
- CustomerForm — إدارة العملاء.
- ReceiptForm — أذون التوريد.
- IssueForm — أذون الصرف.
- StockBalanceForm — أرصدة المخازن.
- ReportViewerForm — عرض التقارير.

## تقارير Crystal Reports

توجد ملفات التقارير داخل مجلد `Reports`:

- `ReceiptReport.rpt` — تقرير إذن التوريد.
- `IssueReport.rpt` — تقرير إذن الصرف.
- `StockBalanceReport.rpt` — تقرير أرصدة المخازن.

## قاعدة البيانات

ملفات SQL موجودة داخل `Database`:

- `CreateDatabase.sql` — إنشاء قاعدة البيانات والجداول والـ Views.
- `Tests.sql` — اختبارات قاعدة البيانات.
- `TEST_CHECKLIST.md` — قائمة اختبار يدوي للتطبيق.

الجداول الرئيسية: `Warehouses`, `Items`, `Suppliers`, `Customers`, `ReceiptHeaders`, `ReceiptDetails`, `IssueHeaders`, `IssueDetails`.

Views: `vw_StockBalance`, `vw_IssueReport`, `vw_ReceiptReport`.

## متطلبات التشغيل

1. Windows.
2. Visual Studio 2022 مع workload **.NET desktop development**.
3. .NET Framework 4.8 Developer Pack / Targeting Pack.
4. SQL Server و SQL Server Management Studio.
5. SAP Crystal Reports for Visual Studio المتوافق مع مراجع المشروع، بالإضافة إلى Runtime المناسب.
6. تشغيل التطبيق على منصة **x64**؛ إعدادات المشروع الحالية تستهدف x64.

## طريقة الإعداد

1. افتح `DyeHouseInventory.sln` في Visual Studio 2022.
2. افتح SQL Server Management Studio وشغّل `Database/CreateDatabase.sql` لإنشاء قاعدة البيانات `DyeHouseInventoryDB`.
3. راجع Connection String في `App.config`. القيمة الافتراضية الحالية تستخدم SQL Express المحلي:
   ```xml
   Data Source=.\\SQLEXPRESS;
   Initial Catalog=DyeHouseInventoryDB;
   Integrated Security=True;
   TrustServerCertificate=True;
   ```
   غيّر `Data Source` إذا كان اسم SQL Server instance لديك مختلفًا.
4. تأكد من تثبيت Crystal Reports والمراجع المطلوبة.
5. اختر منصة x64 ثم نفّذ **Rebuild Solution**.
6. شغّل التطبيق واختبر الشاشات والتقارير.

## بنية المشروع

```text
DyehouseWinForms/
├── Database/
│   ├── CreateDatabase.sql
│   ├── Tests.sql
│   └── TEST_CHECKLIST.md
├── Forms/
│   ├── CustomerForm
│   ├── IssueForm
│   ├── ItemsForm
│   ├── MainForm
│   ├── ReceiptForm
│   ├── ReportViewerForm
│   ├── StockBalanceForm
│   ├── SuppliersForm
│   └── WarehousesForm
├── Reports/
│   ├── IssueReport.rpt
│   ├── ReceiptReport.rpt
│   └── StockBalanceReport.rpt
├── App.config
├── Db.cs
├── Util.cs
├── Program.cs
├── DyeHouseInventory.csproj
└── DyeHouseInventory.sln
```

## ملاحظات

- مجلدات `.vs`, `bin`, و `obj` وملفات `*.user` و `*.suo` ملفات بيئة/ناتج بناء ولا يلزم رفعها إلى GitHub.
- لا ترفع كلمات مرور أو بيانات اتصال سرية أو بيانات مخزون حقيقية.
- قائمة الاختبار `Database/TEST_CHECKLIST.md` تشير إلى ملف Migration باسم `Migration_001_Customers.sql`، لكن هذا الملف غير موجود في النسخة المرفوعة؛ قاعدة البيانات الأساسية تنشئ جدول `Customers` بالفعل داخل `CreateDatabase.sql`. راجع القائمة قبل الاعتماد عليها كخطوات إعداد.
- مجلد Screenshots غير موجود في الأرشيف الحالي؛ أضف صورًا فعلية للشاشات والتقارير بعد إزالة أي بيانات شخصية أو حساسة.

## المطور

**Abdallah Fathii**  
GitHub: [@Abdallahfathii](https://github.com/Abdallahfathii)

---

© DyeHouseInventory
