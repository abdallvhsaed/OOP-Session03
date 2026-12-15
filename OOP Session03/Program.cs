namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1: Overloading, Overriding, and Binding

            /*
             * a) What is the difference between Method Overloading and Method Overriding?
             *
             * 1. Method Overloading (التحميل الزائد للدالة):
             *    - يحدث داخل نفس الكلاس (أو في سياق الوراثة بأسماء متطابقة).
             *    - وجود أكثر من دالة بنفس الاسم ولكن باختلاف في عدد البراميترز (Number of parameters)،
             *      أو نوعها (Types)، أو ترتيبها (Order).
             *    - لا يعتمد على الوراثة ولا يحتاج إلى الكلمات المفتاحية virtual أو override.
             *    - نوع الإرجاع (Return type) وحده لا يكفي للتمييز بين الدوال المحمّلة.
             *
             * 2. Method Overriding (إعادة تعريف الدالة):
             *    - يحدث بين Base Class (Parent) و Derived Class (Child) عبر الوراثة (Inheritance).
             *    - إعادة كتابة تنفيذ دالة موجودة في الكلاس الأب بنفس الاسم ونفس التوقيع (Signature)
             *      ونفس نوع الإرجاع في الكلاس الابن.
             *    - في C# يتم استخدام (virtual أو abstract) في الكلاس الأب و (override) في الكلاس الابن
             *      لتحقيق Run-time Polymorphism.
             */

            /*
             * b) What is the difference between Static Binding and Dynamic Binding?
             *
             * 1. Static Binding / Early Binding (الربط الساكن أو المبكر):
             *    - يتم تحديد الدالة أو العضو المطلوب تنفيذه بواسطة الـ Compiler أثناء وقت الترجمة (Compile Time).
             *    - أسرع في التنفيذ لأنه لا يحتاج لبحث إضافي أثناء التشغيل.
             *    - أمثلته في C#: Method Overloading، والدوال غير الافتراضية (Non-virtual methods)،
             *      والمتغيرات/الدوال الثابتة (static).
             *
             * 2. Dynamic Binding / Late Binding (الربط الديناميكي أو المتأخر):
             *    - يتم تحديد الدالة الفعلية المطلوب تنفيذها أثناء تشغيل البرنامج (Runtime) بناءً على النوع الفعلي
             *      للكائن (Actual Object Type) وليس نوع المرجع (Reference Type).
             *    - يُستخدم مع (virtual / override) في الـ Polymorphism التقليدي، وأيضاً مع الكلمة المفتاحية
             *      dynamic في C# حيث يتم التحقق من الأعضاء في وقت التشغيل.
             *    - يوفر مرونة أكبر ولكنه قد يحمل تكلفة بسيطة مقارنة بالربط الساكن.
             */

            #endregion

            #region Q2: Sealed Classes and Methods

            /*
             * a) What is the purpose of the sealed keyword when applied to a class?
             *
             * - منع أي كلاس آخر من الوراثة منه (Prevents inheritance).
             * - حماية منطق العمل (Business Logic) أو التصميم الداخلي للكلاس من التعديل عبر الوراثة.
             * - تحسين الأداء في بعض السيناريوهات لأن الـ CLR يعرف مسبقاً أنه لا توجد ك classes مشتقة منه.
             */

            /*
             * b) What is the difference between a sealed class and a sealed method?
             *
             * - Sealed Class: يُطبق على الكلاس بالكامل ويمنع أي كلاس آخر من أن يرث منه.
             * - Sealed Method: يُطبق على دالة داخل كلاس مشتق (Derived Class) كانت قد أُعيد تعريفها
             *   بواسطة override، وذلك لمنع الكلاسات الفرعية الأعمق (Grandchild classes) من إعادة
             *   تعريف هذه الدالة مرة أخرى (يوقف سلسلة الـ overriding عند هذه النقطة).
             */

            /*
             * c) Can a sealed method be overridden? Why?
             *
             * - الإجابة: لا (No)، لا يمكن عمل override لـ sealed method.
             * - السبب: لأن الغرض الأساسي من وسم دالة بـ sealed هو إغلاق باب التعديل (Overriding)
             *   عليها في الكلاسات اللاحقة في سلسلة الوراثة؛ كما أن sealed في C# تُستخدم فقط مع
             *   دالة تم عمل override لها بالفعل، وبالتالي فإن السماح بإعادة تعريفها يناقض الهدف منها.
             */

            #endregion

        }
    }
}
