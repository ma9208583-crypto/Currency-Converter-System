# Currency Converter System
# نظام تحويل العملات

## 1. نبذة عن المشروع | Project Overview

مشروع **Currency Converter System** هو تطبيق مكتبي (Desktop Application) تم تطويره باستخدام لغة C# وتقنية Windows Forms، ويهدف إلى إدارة أسعار صرف العملات المخزنة في ملفات JSON يومية، وعرض الأسعار حسب التاريخ، وتحويل المبالغ بين العملات المختلفة، وحفظ أزواج العملات المفضلة مؤقتاً، وتحليل التغيرات التاريخية في أسعار الصرف مقابل الدولار الأمريكي.

يعمل النظام محلياً دون الحاجة إلى اتصال بالإنترنت أو استخدام قاعدة بيانات.

The **Currency Converter System** is a desktop application developed using C# and Windows Forms. It manages daily exchange rate data stored in JSON files, supports currency conversion, temporary favorite currency pairs, and historical exchange rate analysis against the US Dollar.

The application works locally without requiring an internet connection or a database.

---

## 2. أهداف المشروع | Project Objectives

- تطبيق مفاهيم البرمجة كائنية التوجه (Object-Oriented Programming - OOP).
- تصميم واجهات مستخدم باستخدام Windows Forms.
- التعامل مع ملفات JSON وقراءة البيانات منها.
- تنظيم البيانات باستخدام تراكيب البيانات المناسبة (Data Structures).
- تنفيذ عمليات تحويل العملات باستخدام أسعار الصرف.
- تحليل التغيرات التاريخية وعرض النتائج باستخدام الرسوم البيانية.
- التعامل مع الأحداث والتحقق من المدخلات ومعالجة الأخطاء.

---

## 3. المميزات الرئيسية | Main Features

### 3.1 تسجيل الدخول | Login

توفير شاشة تسجيل دخول للتحقق من بيانات المستخدم قبل السماح بالوصول إلى وظائف النظام.

بيانات الدخول التعليمية:
- Username: `Admin`
- Password: `123`

### 3.2 الشاشة الرئيسية | Main Dashboard

تحتوي الشاشة الرئيسية على قائمة جانبية (Sidebar) للتنقل بين وظائف النظام، مع إمكانية طي القائمة أو توسيعها.

### 3.3 أسعار العملات | Exchange Rates

- عرض أسعار العملات مقابل الدولار الأمريكي.
- تحميل ملفات الأسعار اليومية.
- استيراد أكثر من ملف JSON.
- اختيار التاريخ المطلوب من التواريخ المتاحة.
- عرض رمز العملة واسمها وسعرها مقابل دولار واحد.
- عرض عدد العملات وتاريخ البيانات.

### 3.4 تحويل العملات | Currency Conversion

- اختيار العملة المصدر (From Currency).
- اختيار العملة المستهدفة (To Currency).
- إدخال المبلغ المراد تحويله.
- حساب وعرض نتيجة التحويل.
- عرض سعر صرف وحدة واحدة من العملة المصدر.
- استخدام أحدث أسعار الصرف المتاحة.

**معادلة التحويل:**

Result = Amount × (RateTo / RateFrom)

### 3.5 العملات المفضلة | Favorites

- حفظ أزواج العملات المستخدمة بشكل متكرر.
- منع إضافة الزوج نفسه أكثر من مرة.
- استخدام الزوج المحفوظ مباشرة في شاشة التحويل.
- حذف أزواج العملات من القائمة.
- الاحتفاظ بالمفضلة في الذاكرة طوال جلسة الاستخدام فقط.

### 3.6 التحليل التاريخي | Historical Analysis

- اختيار العملة المطلوب تحليلها.
- تحديد بداية ونهاية الفترة الزمنية.
- عرض التغيرات التاريخية في سعر العملة مقابل الدولار.
- تمثيل البيانات باستخدام الرسم البياني (Chart).
- حساب المتوسط الحسابي (Average) وأعلى سعر (Maximum) وأدنى سعر (Minimum).
- عرض عدد الأيام التي تتوفر لها بيانات.

---

## 4. التقنيات المستخدمة | Technologies Used

| التقنية | الاستخدام |
|---|---|
| C# | لغة البرمجة |
| Windows Forms | تصميم واجهات المستخدم |
| .NET Framework 4.7.2 | بيئة تشغيل التطبيق |
| Newtonsoft.Json 13.0.4 | قراءة ومعالجة ملفات JSON |
| Microsoft Visual Studio | بيئة تطوير المشروع |
| Git & GitHub | إدارة الإصدارات واستضافة المشروع |

---

## 5. هيكل المشروع | Project Structure

تم تنظيم المشروع في مجلدات مستقلة لتسهيل إدارة الكود وفصل مسؤوليات أجزاء النظام.

```text
CurrencyConverterApp/
│
├── Forms/
│   ├── BaseForm.cs
│   ├── LoginForm.cs
│   ├── MainForm.cs
│   ├── RatesForm.cs
│   ├── ConverterForm.cs
│   ├── FavoritesForm.cs
│   └── HistoricalAnalysisForm.cs
│
├── Models/
│   ├── CurrencyRate.cs
│   ├── ExchangeRateData.cs
│   ├── FavoritePair.cs
│   ├── IExchangeRateProvider.cs
│   └── IFileStorage.cs
│
├── Services/
│   ├── CurrencyConverterService.cs
│   ├── CurrencyRateService.cs
│   ├── FavoritesService.cs
│   ├── HistoricalAnalysisService.cs
│   ├── JsonFileService.cs
│   └── RateArchiveService.cs
│
├── Data/
│   └── Daily JSON Files
│
├── App.config
├── Program.cs
└── README.md
```

---

## 6. شرح الأصناف | Classes Description

### 6.1 Forms

تحتوي على واجهات المستخدم التي يتعامل معها المستخدم مباشرة.

| Class | الوظيفة |
|---|---|
| BaseForm | توفير أساس مشترك للنوافذ التي ترث منه. |
| LoginForm | عرض شاشة تسجيل الدخول والتحقق من بيانات الدخول. |
| MainForm | إدارة الشاشة الرئيسية والقائمة الجانبية والتنقل بين النوافذ. |
| RatesForm | عرض أسعار العملات واستيراد ملفات JSON. |
| ConverterForm | تنفيذ عمليات تحويل العملات وعرض النتائج. |
| FavoritesForm | عرض أزواج العملات المفضلة وإدارتها. |
| HistoricalAnalysisForm | عرض التحليل التاريخي والرسم البياني والإحصائيات. |

### 6.2 Models

تحتوي على الأصناف والواجهات المستخدمة لتمثيل البيانات وتحديد بعض العمليات المشتركة.

| Class / Interface | الوظيفة |
|---|---|
| CurrencyRate | تمثيل بيانات سعر العملة. |
| ExchangeRateData | تمثيل بيانات ملف أسعار الصرف، بما يشمل التاريخ والعملة المرجعية والأسعار. |
| FavoritePair | تمثيل زوج العملات المفضل. |
| IExchangeRateProvider | واجهة تحدد العمليات المتعلقة بتوفير أسعار الصرف. |
| IFileStorage | واجهة تحدد عملية قراءة بيانات أسعار الصرف من الملفات. |

### 6.3 Services

تحتوي على منطق العمل (Business Logic)، وتفصل العمليات الأساسية عن واجهات المستخدم.

| Class | الوظيفة |
|---|---|
| CurrencyConverterService | تنفيذ عمليات تحويل العملات باستخدام أسعار الصرف. |
| CurrencyRateService | إدارة بيانات أسعار العملات وتوفير الأسعار اللازمة للنظام. |
| FavoritesService | إدارة أزواج العملات المفضلة وإضافة الأزواج وحذفها ومنع تكرارها. |
| HistoricalAnalysisService | معالجة البيانات التاريخية وتجهيز المعلومات اللازمة للتحليل والإحصائيات. |
| JsonFileService | قراءة بيانات أسعار الصرف من ملفات JSON. |
| RateArchiveService | إدارة أرشيف أسعار الصرف والتعامل مع البيانات المتاحة حسب التاريخ. |

---

## 7. البرمجة كائنية التوجه | Object-Oriented Programming (OOP)

تم تنظيم المشروع بالاعتماد على مفاهيم البرمجة كائنية التوجه، ومن أهمها:

### Encapsulation – التغليف

استخدام الأصناف لتنظيم البيانات والعمليات المرتبطة بها، والتحكم في الوصول إلى البيانات من خلال محددات الوصول المناسبة.

### Abstraction – التجريد

استخدام الواجهات (Interfaces) لتحديد العمليات المطلوبة وفصل تعريف العمليات عن طريقة تنفيذها.

### Inheritance – الوراثة

استخدام الوراثة لمشاركة الخصائص والسلوكيات المشتركة بين النوافذ، مثل الاعتماد على BaseForm.

### Polymorphism – تعدد الأشكال

الاستفادة من الواجهات والأنواع المشتركة للتعامل مع تنفيذات مختلفة من خلال مرجع واحد.

---

## 8. تراكيب البيانات | Data Structures

يعتمد النظام على تراكيب البيانات المناسبة لطبيعة المعلومات والعمليات المطلوبة، ومن التراكيب المرتبطة بالمشروع:

| Data Structure | الاستخدام |
|---|---|
| Dictionary | تخزين رموز العملات وأسعار الصرف المرتبطة بها. |
| SortedList | تنظيم أرشيف أسعار الصرف حسب التاريخ. |
| List | التعامل مع مجموعات البيانات والنتائج المعروضة. |
| Tuple | تمثيل أزواج العملات المفضلة. |
| DataTable | تجهيز البيانات وعرضها في بعض جداول النظام. |
| BindingSource | ربط البيانات بعناصر واجهة المستخدم وإدارة عرضها. |

---

## 9. إدارة ملفات JSON | JSON File Management

يعتمد النظام على ملفات JSON مستقلة، يمثل كل ملف منها بيانات أسعار الصرف ليوم محدد.

تحتوي الملفات على الحقول الأساسية التالية:

- `date`: تاريخ أسعار الصرف.
- `base`: العملة المرجعية، وهي USD.
- `rates`: أسعار العملات مقابل دولار أمريكي واحد.

مثال على بنية البيانات:

```json
{
  "date": "2026-12-01",
  "base": "USD",
  "rates": {
    "USD": 1.0,
    "ILS": 3.2482,
    "JOD": 0.709,
    "EGP": 54.3525
  }
}
```

يتحقق النظام من البيانات عند قراءة الملفات، ويتعامل مع أخطاء القراءة والبيانات غير الصحيحة.

---

## 10. حالات الاختبار | Test Cases

تم إعداد حالات الاختبار التالية للتحقق من وظائف النظام. يتم تسجيل النتيجة الفعلية لكل اختبار بعد تنفيذه.

| رقم | حالة الاختبار | النتيجة المتوقعة | النتيجة الفعلية |
|---|---|---|---|
| TC01 | تسجيل الدخول باستخدام Admin / 123 | فتح الشاشة الرئيسية | يحدد بعد الاختبار |
| TC02 | إدخال كلمة مرور خاطئة | رفض تسجيل الدخول وعرض رسالة مناسبة | يحدد بعد الاختبار |
| TC03 | استيراد ملف JSON صحيح | قراءة الملف وتحديث الأرشيف | يحدد بعد الاختبار |
| TC04 | اختيار تاريخ مختلف | تحديث جدول الأسعار | يحدد بعد الاختبار |
| TC05 | تحويل USD إلى ILS | حساب المبلغ بصورة صحيحة | يحدد بعد الاختبار |
| TC06 | تحويل ILS إلى USD | حساب المبلغ بصورة صحيحة | يحدد بعد الاختبار |
| TC07 | إضافة زوج عملات للمفضلة مرتين | الاحتفاظ بزوج واحد فقط | يحدد بعد الاختبار |
| TC08 | استخدام زوج مفضل | فتح شاشة التحويل بالعملتين المحددتين | يحدد بعد الاختبار |
| TC09 | حذف زوج من المفضلة | إزالة الزوج من الجدول | يحدد بعد الاختبار |
| TC10 | عرض التحليل التاريخي | عرض الرسم البياني والإحصائيات | يحدد بعد الاختبار |
| TC11 | تسجيل الخروج | العودة إلى شاشة الدخول ومسح المفضلة | يحدد بعد الاختبار |

---

## 11. المصادر والمراجع | References

تم الاستعانة بالمراجع التقنية التالية لفهم التقنيات المستخدمة وتطوير أجزاء المشروع:

1. Microsoft Learn – C# Documentation  
   https://learn.microsoft.com/en-us/dotnet/csharp/

2. Microsoft Learn – Windows Forms Documentation  
   https://learn.microsoft.com/en-us/dotnet/desktop/winforms/

3. Microsoft Learn – .NET Framework Documentation  
   https://learn.microsoft.com/en-us/dotnet/framework/

4. Newtonsoft.Json – Official Documentation  
   https://www.newtonsoft.com/json/help/html/Introduction.htm

5. Git Documentation  
   https://git-scm.com/doc

6. GitHub Documentation  
   https://docs.github.com/

---

## 12. متطلبات التشغيل | System Requirements

لتشغيل المشروع، يجب توفر:

- Windows Operating System.
- Microsoft Visual Studio.
- .NET Framework 4.7.2.
- Newtonsoft.Json 13.0.4.

## 13. طريقة تشغيل المشروع | How to Run

1. تنزيل المشروع من GitHub باستخدام Download ZIP أو Git Clone.
2. فك ضغط الملفات إذا تم تنزيل المشروع بصيغة ZIP.
3. فتح ملف Solution باستخدام Microsoft Visual Studio.
4. التأكد من توفر مكتبة Newtonsoft.Json.
5. تنفيذ Build أو Rebuild للمشروع.
6. تشغيل التطبيق باستخدام F5.

---

## 14. الهدف التعليمي | Educational Purpose

تم تطوير هذا المشروع كجزء من المشروع النهائي لمساق البرمجة المرئية (Visual Programming)، بهدف تطبيق المفاهيم العملية التي تمت دراستها في لغة C#، والتعرف على تطوير تطبيقات سطح المكتب باستخدام Windows Forms، وتنظيم الكود باستخدام البرمجة كائنية التوجه، والتعامل مع الملفات وتراكيب البيانات والأحداث.

This project was developed as the final project for the Visual Programming course. It aims to apply practical C# programming concepts, develop desktop applications using Windows Forms, and practice Object-Oriented Programming, file handling, data structures, and event handling.

---

## 15. المستودع | GitHub Repository

**Repository Name:** Currency-Converter-System

**GitHub Link:**

https://github.com/ma9208583-crypto/Currency-Converter-System

---

**Developed using C# and Windows Forms.**
