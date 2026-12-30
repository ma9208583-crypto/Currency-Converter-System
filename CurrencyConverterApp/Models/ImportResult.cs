using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    // نتيجة استيراد ملفات الأسعار
    public class ImportResult
    {
        // أسماء الملفات التي تم استيرادها
        public List<string> ImportedFiles { get; private set; }

        // الملفات المرفوضة مع سبب الرفض
        public List<string> RejectedFiles { get; private set; }

        public ImportResult()
        {
            ImportedFiles = new List<string>();
            RejectedFiles = new List<string>();
        }
    }
}
