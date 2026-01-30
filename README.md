# Depi_Csharp_d3
C# بتركّز على التعامل مع البيانات والنصوص، وفهم الفرق بين الأنواع المختلفة وطريقة التعامل الصح معها.

بدأنا بشرح Parsing وتحويل البيانات من string إلى int باستخدام:

int.Parse

int.TryParse
مع توضيح ليه TryParse هو الاختيار الأفضل في البرامج اللي بتتعامل مع المستخدمين، لأنه بيمنع حدوث Runtime Exceptions وبيخلي البرنامج أكثر أمانًا.

بعد كده اتكلمنا عن:

استخدام try-catch لمعالجة الأخطاء المحتملة

الفرق بين Value Types و Reference Types

إزاي تغيير قيمة كائن عن طريق Reference واحدة بيأثر على كل الـ References اللي بتشير لنفس الكائن

مفهوم Reference Equality في .NET

كمان شرحنا:

دالة GetHashCode() والغرض الحقيقي منها

ليه الـ string immutable في C#

تأثير التعديل على string على الذاكرة والأداء

بعدها انتقلنا لشرح String Formatting وطرق عرض النصوص:

Concatenation (+)

Composite Formatting (string.Format)

String Interpolation ($)
وليه String Interpolation هي الأكثر استخدامًا حاليًا

وفي الجزء الأخير ركّزنا على StringBuilder:

ليه اتصمم

إزاي بيعالج مشكلة التعديل المتكرر على النصوص

استخدام الدوال:

Append

Replace

Insert

Remove

وحذف النص من مكان معين لحد آخر الـ StringBuilder

✅ Outcome

بنهاية المحتوى، بقي عندنا فهم قوي لـ:

التعامل الآمن مع إدخال المستخدم

إدارة النصوص بكفاءة

تحسين الأداء واستهلاك الذاكرة في C#

اختيار الأداة الصح (string vs StringBuilder) حسب السيناريو
