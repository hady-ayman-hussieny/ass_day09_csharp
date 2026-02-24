using System;
using day09.part01;
using day09.part02;


namespace day09
{
    public class Program
    {
        static void Main()
        {
            #region part01
            #region Problem01
            //Console.Write("Enter a number (1 to 7): ");
            //string input = Console.ReadLine();


            //if (int.TryParse(input, out int dayNumber))
            //{

            //    Weekdays selectedDay = (Weekdays)dayNumber;


            //    if (Enum.IsDefined(typeof(Weekdays), selectedDay))
            //    {
            //        Console.WriteLine($"The day is: {selectedDay}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Error: Please enter a number between 1 and 7.");
            //    }
            //}


            #endregion

            #region Question01
            //1. Database and API Compatibility
            //2. Meaningful "Starting" Values
            //3. Interoperability 
            #endregion

            #region Problem02

            //Console.Write("Enter a number : ");
            //string input = Console.ReadLine();


            //if (int.TryParse(input, out int grad))
            //{

            //    Grades Grades = (Grades)grad;


            //    if (Enum.IsDefined(typeof(Grades), grad))
            //    {
            //        Console.WriteLine($"The grad  is: {grad}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Error: Please enter a  valid number");
            //    }
            //}
            #endregion

            #region Question02
            // the output will be  the number that we enter because we are converting
            // the number to enum and thenwe are converting it back to number when we print it
            #endregion

            #region Problem03

            //Person p1 = new Person { Name = "Ahmed", Age = 30, Dept = Department.IT };


            //Person p2 = new Person { Name = "Sara", Age = 25, Dept = Department.HR };


            //Console.WriteLine("Staff Details:");
            //Console.WriteLine("--------------");
            //p1.PrintDetails();
            //p2.PrintDetails();


            #endregion

            #region Question03
            // we use it for Custom Logic and Dynamic Binding
            #endregion

            #region Problem04

            //Child employee = new Child();


            //employee.Salary = 5000.50;


            //Console.WriteLine("Displaying Record Details:");
            //Console.WriteLine("--------------------------");
            //employee.DisplaySalary();


            //Console.WriteLine("\nNote: No class inheriting from Child can override this Salary property.");


            #endregion

            #region Question04
            // we can't  use it  for Security & Stability and Performance Optimization
            #endregion

            #region Problem05
            //double l = 10.5;
            //double w = 5.0;


            //double perimeter = Utility.CalculatePerimeter(l, w);

            //Console.WriteLine("Rectangle Dimensions:");
            //Console.WriteLine("-------------------------");
            //Console.WriteLine($"The Perimeter is:({l}*{w})+2  = {perimeter}");
            #endregion

            #region Question05
            //Object Members: يتم استدعاؤها عن طريق اسم الكائن ( p1.Name).

            //Static Members: يتم استدعاؤها عن طريق اسم الكلاس مباشرة( Utility.CalculatePerimeter).
            #endregion

            #region Problem06
            //ComplexNumber num1 = new ComplexNumber(3, 2);
            //ComplexNumber num2 = new ComplexNumber(1, 4);

            //ComplexNumber result = num1 * num2;

            //Console.WriteLine($" result {num1}*{num2}= {result}");
            #endregion

            #region Question06
            //1. معاملات يمكن تحميلها 
            // المعاملات الحسابية: +, -, *, /, %.
            //المعاملات الأحادية: +, -, !, ~, ++, --, true, false.
            //معاملات المقارنة: ==, !=, <, >, <=, >=.


            //2. معاملات لا يمكن تحميله
            //المعاملات المنطقية: &&, ||.
            //معاملات الوصول للأعضاء: . و ->.
            //معاملات الإسناد: =, +=, -=, *=, /=, %=.
            //معاملات أخرى: sizeof, typeof, checked, unchecked, default, delegate.
            #endregion

            #region Problem07
            //int sizeInt = sizeof(GenderDefault);
            //int sizeByte = sizeof(GenderByte);

            //Console.WriteLine("--- مقارنة استهلاك الذاكرة ---");
            //Console.WriteLine($"حجم النوع الافتراضي (int):  {sizeInt} bytes");
            //Console.WriteLine($"حجم النوع المعدل (byte):   {sizeByte} byte");

            //int count = 1000000; // مليون عنصر
            //long totalIntMemory = (long)sizeInt * count;
            //long totalByteMemory = (long)sizeByte * count;

            //Console.WriteLine("\n--- عند تخزين مليون عنصر في مصفوفة ---");
            //Console.WriteLine($"المساحة مع int:  {totalIntMemory / 1024.0 / 1024.0:F2} MB");
            //Console.WriteLine($"المساحة مع byte: {totalByteMemory / 1024.0 / 1024.0:F2} MB");

            //GenderByte g = GenderByte.Female;
            //Console.WriteLine($"\nالقيمة المخزنة لـ {g} هي: {(byte)g}");
            #endregion

            #region Question07
            // Memory Optimization, Database Mapping,Networking & Serialization and Large Ranges
            #endregion

            #region Problem08
            //double c = 37.0; // درجة حرارة جسم الإنسان الطبيعية بالسيلزيوس
            //double f = 98.6; // درجة حرارة جسم الإنسان الطبيعية بالفهرنهايت


            //double convertedToF = Utility.CelsiusToFahrenheit(c);
            //double convertedToC = Utility.FahrenheitToCelsius(f);

            //Console.WriteLine($"{c}°C تساوي بالفهرنهايت: {convertedToF:F1}°F");
            //Console.WriteLine($"{f}°F تساوي بالسيلزيوس: {convertedToC:F1}°C");


            #endregion

            #region Question08
            // becuse  Unreachable Code
            #endregion

            #region Problem09
            //Console.WriteLine("plese enter your rate :");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Grades userGrade))
            //{
            //    Console.WriteLine($"your grad is : {userGrade}");

            //    if (userGrade == Grades.Fail)
            //    {
            //        Console.WriteLine("you need to do more ");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("it is not exest plese try agein");
            //}
            #endregion

            #region Question09
            //1. تجنب توقف البرنامج
            //2. نظافة الكود (Readability)
            //4. تحسين الأداء (Performance)
            #endregion

            #region Problem10
            //Employee[] employees = {
            //new Employee(101, "Ahmed"),
            //new Employee(102, "Sara"),
            //new Employee(103, "Omar")};

            //Employee target = new Employee(102, "Sara");

            //int index = Helper2<Employee>.SearchArray(employees, target);

            //if (index != -1)
            //{
            //    Console.WriteLine($"we found it {index}");
            //}
            //else
            //{
            //    Console.WriteLine("not avilaple ");
            //}
            #endregion

            #region Question10
            //(Classes) - Reference Types
            // ==: يقارن المراجع دائماً  
            // Equals: هي دالة افتراضية  موروثة من كلاس Object

            //(Structs) - Value Types
            //==: لا يعمل تلقائياً مع الـ Struct! إذا حاولت استخدامه لمقارنة هيكلين
            //Equals:تقوم هذه الدالة تلقائياً بمقارنة جميع الحقول  داخل الهيكل
            #endregion

            #region Problem11
            //int maxInt = Helper.Max(10, 25);
            //Console.WriteLine($"الأكبر بين 10 و 25 هو: {maxInt}");

            //double maxDouble = Helper.Max(15.5, 7.2);
            //Console.WriteLine($"الأكبر بين 15.5 و 7.2 هو: {maxDouble}");

            //string maxString = Helper.Max("Apple", "Zebra");
            //Console.WriteLine($"الأكبر (أبجدياً) بين Apple و Zebra هو: {maxString}");
            #endregion

            #region Question11
            //SavingsAccount myAcc = new SavingsAccount();
            //Processor.ResetAccount(myAcc);
            #endregion

            #region Problem12
            //int[] numbers = { 10, 20, 30, 20, 40, 20 };
            //Console.WriteLine("before any thing");
            //Helper2<int>.PrintArray(numbers);

            //Helper2<int>.ReplaceArray(numbers, 20, 99);

            //Console.WriteLine("after amendment");
            //Helper2<int>.PrintArray(numbers);

            //Console.WriteLine("\n" + new string('-', 30) + "\n");

            //string[] fruits = { "Apple", "Banana", "Orange", "Banana" };
            //Console.WriteLine("before amentment");
            //Helper2<string>.PrintArray(fruits);

            //Helper2<string>.ReplaceArray(fruits, "Banana", "Mango");

            //Console.WriteLine("after amendment");
            //Helper2<string>.PrintArray(fruits);
            #endregion

            #region Question12
            //Generic Classes
            //يتم تعريف النوع العام بجانب اسم الكلاس، ويصبح هذا النوع متاحاً لجميع الأعضاء 

            //Generic Methods
            //  يتم تعريف النوع العام بجانب اسم الدالة فقط، ولا يشترط أن يكون الكلاس نفسه عاماً.
            #endregion

            #region Problem13
            //Rectangle rectA = new Rectangle(10, 5);
            //Rectangle rectB = new Rectangle(20, 15);

            //Console.WriteLine($"Rectangle A: {rectA}");
            //Console.WriteLine($"Rectangle B: {rectB}");

            //GeometryHelper.Swap(ref rectA, ref rectB);

            //Console.WriteLine("\nafter ");
            //Console.WriteLine($"Rectangle A: {rectA}");
            //Console.WriteLine($"Rectangle B: {rectB}");
            #endregion

            #region Question13
            //1. تقليل تكرار الكود
            //2. سهولة الصيانة
            //5. استنتاج النوع
            #endregion

            #region Problem14
            //    Department hr = new Department(1, "HR");
            //    Department it = new Department(2, "IT");

            //    Employee[] employees = {
            //    new Employee(101, "Ahmed", it),
            //    new Employee(102, "Sara", hr),
            //    new Employee(103, "Mona", it),
            //    new Employee(104, "Ziad", hr)
            //};

            //    Console.WriteLine("sershing on IT...");
            //    var itStaff = Helper2.SearchByDepartment(employees, it);

            //    foreach (var emp in itStaff)
            //    {
            //        Console.WriteLine($"we found {emp}");
            //    }
            #endregion

            #region Question14
            //1. الدقة عند جلب البيانات من مصادر خارجية
            //2. تجاوز مقارنة المراجع (Reference Equality)
            #endregion

            #region Problem15
            //CircleStruct s1 = new CircleStruct(5, "Red");
            //CircleStruct s2 = new CircleStruct(5, "Red");

            //Console.WriteLine("--- مقارنة الـ Struct (Value Type) ---");
            //Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}"); 
            //Console.WriteLine($"s1 == s2: {s1 == s2}");           

            //Console.WriteLine("\n" + new string('-', 30) + "\n");

            //// --- تجربة الـ Class ---
            //CircleClass c1 = new CircleClass(5, "Red");
            //CircleClass c2 = new CircleClass(5, "Red");
            //CircleClass c3 = c1; 
            //Console.WriteLine("--- مقارنة الـ Class (Reference Type) ---");
            //Console.WriteLine($"c1.Equals(c2): {c1.Equals(c2)}");
            //Console.WriteLine($"c1 == c2: {c1 == c2}");           
            //Console.WriteLine($"c1 == c3: {c1 == c3}");
            #endregion

            #region Question15
            //ماذا لو كان الـ struct يحتوي على مصفوفة (Array)؟
            //هل يجب مقارنة مراجع المصفوفات أم محتويات المصفوفات عنصراً بعنصر؟


            #endregion
            #endregion




            #region part02

            #region Problem01
            //    int[] numbers = { 1, 2, 3, 4, 5 };
            //    int[] revNumbers = ArrayUtils.ReverseArray(numbers);
            //    Console.WriteLine("الأرقام معكوسة: " + string.Join(", ", revNumbers));

            //    string[] words = { "C#", "Java", "Python" };
            //    string[] revWords = ArrayUtils.ReverseArray(words);
            //    Console.WriteLine("النصوص معكوسة: " + string.Join(", ", revWords));

            //    Student[] students = {
            //    new Student { Name = "Ahmed" },
            //    new Student { Name = "Sara" }
            //};
            //    Student[] revStudents = ArrayUtils.ReverseArray(students);
            //    Console.WriteLine("الكائنات معكوسة: " + string.Join(", ", (object[])revStudents));
            #endregion

            #region Problem02
            //CustomStack<string> history = new CustomStack<string>();

            //history.Push("الصفحة الرئيسية");
            //history.Push("صفحة المنتجات");
            //history.Push("صفحة الدفع");

            //Console.WriteLine($"العنصر في القمة (Peek): {history.Peek()}"); // صفحة الدفع

            //Console.WriteLine($"إزالة العنصر (Pop): {history.Pop()}");    // صفحة الدفع
            //Console.WriteLine($"العنصر الجديد في القمة: {history.Peek()}");
            #endregion

            #region Problem03
            //string[] fruits = { "Apple", "Banana", "Cherry" };
            //string[] reversed = SwapHelper.ReferenceEquals(fruits);
            //Console.WriteLine($"عكس المصفوفة: {string.Join(", ", reversed)}");

            //CustomStack<int> numbersStack = new CustomStack<int>();
            //numbersStack.Push(10);
            //numbersStack.Push(20);
            //Console.WriteLine($"Peek من المكدس: {numbersStack.Peek()}"); // سيعرض 20

            //int[] numbers = { 1, 2, 3, 4 };
            //SwapHelper.SwapElements(numbers, 0, 3); // تبديل 1 مع 4
            //Console.WriteLine($"المصفوفة بعد التبديل: {string.Join(", ", numbers)}");
            #endregion

            #region Problem04
            //    int[] numbers = { 5, 12, 8, 20, 3 };
            //    Console.WriteLine("Max Number: " + FindMax(numbers));

            //    string[] names = { "Ahmed", "Ziad", "Mona" };
            //    Console.WriteLine("Max String: " + FindMax(names));
            //}

            //public static T FindMax<T>(T[] array) where T : IComparable<T>
            //{
            //    if (array == null || array.Length == 0)
            //        throw new ArgumentException("المصفوفة فارغة أو غير موجودة");

            //    T max = array[0]; 

            //    foreach (T item in array)
            //    {
            //        if (item.CompareTo(max) > 0)
            //        {
            //            max = item;
            //        }
            //    }

            //    return max;
            #endregion 
            #endregion



        }
    }
}
