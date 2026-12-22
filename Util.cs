using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace DyeHouseInventory
{
    // دوال مساعدة لقراءة التاريخ والأرقام بشكل ثابت بغض النظر عن لغة الويندوز
    public static class Util
    {
        public const string DateFormat = "yyyy-MM-dd";

        // يحوّل الأرقام العربية (٠١٢...) والفاصلة العربية إلى أرقام إنجليزية
        private static string Normalize(string s)
        {
            if (s == null) return string.Empty;

            StringBuilder sb = new StringBuilder(s.Length);
            foreach (char c in s.Trim())
            {
                if (c >= '\u0660' && c <= '\u0669') sb.Append((char)('0' + (c - '\u0660')));
                else if (c >= '\u06F0' && c <= '\u06F9') sb.Append((char)('0' + (c - '\u06F0')));
                else if (c == '\u066B' || c == ',' || c == '\u060C') sb.Append('.');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        public static bool TryParseDecimal(object value, out decimal result)
        {
            result = 0;
            if (value == null) return false;
            return decimal.TryParse(
                Normalize(Convert.ToString(value, CultureInfo.InvariantCulture)),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out result);
        }

        public static bool TryParseDate(string text, out DateTime result)
        {
            return DateTime.TryParseExact(
                Normalize(text).Replace('/', '-'),
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result);
        }

        // ===== تحويل أخطاء SQL إلى رسائل عربية مفهومة =====
        // action: حفظ / تعديل / حذف / تحميل ... ، entity: المخزن / الصنف / العميل ...
        public static string ErrorMessage(Exception ex, string action, string entity)
        {
            SqlException sql = ex as SqlException;

            if (sql != null)
            {
                string msg = sql.Message ?? string.Empty;

                switch (sql.Number)
                {
                    case 2627:
                    case 2601:
                        return DuplicateMessage(msg);

                    case 547:
                        return ConstraintMessage(msg, entity);

                    case 515:
                        return "فيه بيانات مطلوبة ناقصة. اكمل كل الخانات ثم حاول مرة أخرى.";

                    case 8152:
                    case 2628:
                        return "النص المكتوب أطول من الحد المسموح. اختصره وحاول مرة أخرى.";

                    case 1205:
                        return "العملية تعارضت مع عملية أخرى في نفس اللحظة. حاول مرة أخرى.";

                    case -2:
                        return "انتهت مهلة الاتصال بقاعدة البيانات. حاول مرة أخرى.";

                    case -1:
                    case 2:
                    case 53:
                    case 4060:
                    case 18456:
                    case 10060:
                        return "تعذر الاتصال بقاعدة البيانات. تأكد من تشغيل SQL Server (SQLEXPRESS) ومن إعداد الاتصال في App.config.";
                }
            }

            return "تعذر " + action + " " + entity + ".\nالتفاصيل: " + ex.Message;
        }

        private static string DuplicateMessage(string msg)
        {
            string table = Extract(msg, "object 'dbo\\.(\\w+)'");

            switch (table)
            {
                case "Warehouses": return "اسم المخزن مستخدم بالفعل. اكتب اسمًا مختلفًا.";
                case "Items": return "كود الصنف مستخدم بالفعل. اكتب كودًا مختلفًا.";
                case "ReceiptHeaders": return "رقم إذن الوارد مستخدم بالفعل. اكتب رقمًا جديدًا.";
                case "IssueHeaders": return "رقم إذن الصرف مستخدم بالفعل. اكتب رقمًا جديدًا.";
                case "Suppliers": return "اسم المورد مستخدم بالفعل.";
                case "Customers": return "اسم العميل مستخدم بالفعل.";
                default: return "القيمة المكتوبة موجودة بالفعل ولا يمكن تكرارها.";
            }
        }

        private static string ConstraintMessage(string msg, string entity)
        {
            if (msg.IndexOf("DELETE statement", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                string reason;

                switch (Extract(msg, "table \"dbo\\.(\\w+)\""))
                {
                    case "Items": reason = "أصناف"; break;
                    case "ReceiptDetails":
                    case "ReceiptHeaders": reason = "أذون وارد"; break;
                    case "IssueDetails":
                    case "IssueHeaders": reason = "أذون صرف"; break;
                    default: reason = "بيانات أخرى"; break;
                }

                return "لا يمكن حذف " + entity + " لأنه مرتبط بـ" + reason +
                       ".\nاحذف السجلات المرتبطة أولاً، أو اتركه كما هو.";
            }

            return "البيانات المختارة غير صحيحة أو تم حذفها. اختار قيمة صحيحة من القائمة.";
        }

        private static string Extract(string text, string pattern)
        {
            Match m = Regex.Match(text, pattern);
            return m.Success ? m.Groups[1].Value : string.Empty;
        }

        // يعرض الكمية بخانة عشرية واحدة على الأقل: 20 -> 20.0 ، 20.5 -> 20.5 ، 20.055 -> 20.055
        public static string FormatQty(object value)
        {
            decimal d;
            if (value is decimal) d = (decimal)value;
            else if (!TryParseDecimal(value, out d)) return string.Empty;

            return d.ToString("0.0##", CultureInfo.InvariantCulture);
        }
        public const string QtyGridFormat = "0.0##";
    }
}
