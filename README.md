# FoodMenuApp

تطبيق Windows Forms لإدارة أصناف الطعام باستخدام C# وSQL Server على .NET Framework 4.8.

## التشغيل

1. افتح SQL Server Management Studio واتصل بالخادم المحلي.
2. نفّذ `Database.sql` في قاعدة البيانات `test`. ينشئ الملف جدول `FoodItems` ويضيف بيانات تجريبية.
3. افتح `FoodMenuApp.sln` في Visual Studio.
4. شغّل المشروع بالضغط على F5.

يستخدم التطبيق سلسلة الاتصال التالية:

`Data Source=.;Initial Catalog=test;Integrated Security=True`

إذا كان SQL Server Express مثبتاً باسم المثيل `SQLEXPRESS`، غيّر `Data Source=.` إلى `Data Source=.\SQLEXPRESS` في `database_connection.cs`.

## الملفات

- `Form1.cs` و`Form1.Designer.cs`: الواجهة وأحداث الأزرار والجدول.
- `FoodItem.cs`: خصائص الصنف وعمليات قاعدة البيانات.
- `database_connection.cs`: إنشاء اتصال SQL Server.
- `Database.sql`: إنشاء الجدول وقيوده والبيانات التجريبية.
- `Documentation.md`: شرح المشروع باللغة العربية.
- `Test_Cases.md`: حالات الاختبار.
- `ClassDiagram.md`: مخطط Mermaid للأصناف.
