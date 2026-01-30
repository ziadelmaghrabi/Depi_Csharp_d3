using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Channels;
using System.Transactions;

namespace csharpday3
{
    internal class Program
    {
        class myclass
        {
            public int value;
        }

        static void Main(string[] args)
        {
            //string age1;
            //int age2;

            //Console.Write("enter your age in feiled :");
            // age1= Console.ReadLine();

            //age2 = int.Parse(age1);  // use parse 
            //age2 = Convert.ToInt32(age1); //use Toint32

            //Console.WriteLine("your age is ="+age2);

            //Console.WriteLine(age2.GetType()); //return type
            ////
            //// Console.WriteLine(age == 0 ? "invalid" : "valid"); //Ternary Operator  //--> self info 
            ////-----------------------------------------------------------------------------------------------
            ////
            //Console.Write("enter your age in feiled :");
            //age1 = Console.ReadLine();
            //try  // الكود ال ممكن يسبب عندى خطأ 
            //{
            //    age2 = int.Parse(age2);
            //    Console.WriteLine("your age is =" + age2);
            //}
            //catch (input-notnumber)    // هنا بتعامل مع الاخطاء ال ممكن تسببلى exception
            //    {
            //    Console.WriteLine("error:please enter number ");
            //    }
            //catch (largeofrange)
            //{
            //    Console.WriteLine("the numer is not valid:large from range");
            //}
            // -------------------------------------------------------------------------------------------------------
            // Question1: What is the difference between int.Parse and Convert.ToInt32 when
            //handling null inputs ?

            //- in (Convert.ToInt32) بتحط القيمه =0 ومفيش exception
            //- in(int.parse)  مبتقبلش null ,لازم يكون string يحتوى على رقم (exception found) 

            //------------------------------------------------------------------------------------------------------
            //int num;
            //console.write("enter number:");
            //int.tryparse(console.readline(), out num);
            //console.writeline("the number is " + num);
            //if (num == 0)   //found exception
            //{
            //    console.writeline("num is invalid:please enter number");
            //}
            //else
            //{
            //    console.writeline("the number is valid " + num);
            //}

            //Console.WriteLine(num==0 ? " number is invalid " : "number is valid "); //ternary operator 
            //--------------------------------------------------------------------------------------------------------

            // Question2: Why is TryParse recommended over Parse in user-facing applications?

            //--1(parse)--> (found exception) لو المستخدم دخل قيمة غير رقميه
            //--2(tryparse)-->تقدر تتعامل مع الادخال  لو صح تدى ال قيمه لو غلط تدى false   (no exception )
            //------------------------------------------------------------------------------------------------------------

            //int obj = 54949;
            //Console.WriteLine("object is = "+obj);
            //Console.WriteLine("hashcode is = "+obj.GetHashCode());



            //string obj = "Zeyad";
            //Console.WriteLine("obj is = "+obj);
            //Console.WriteLine("hashcode is = "+ obj.GetHashCode());


            //double obj = 230.56;
            //Console.WriteLine("object is = " + obj);
            //Console.WriteLine("hashcode is = "+obj.GetHashCode());


            //------------------------------------------------------------------------------------------------------------------
            //Question3: Explain the real purpose of the GetHashCode() method.

            //  تُستخدم لإعطاء رقم يمثل الكائن (hash code) 

            //  هذا الرقم يُستخدم لتسريع عمليات البحث والتخزين في هياكل البيانات المعتمدة على الهاش، مثل:

            // Dictionary ,hashtabl
            //-----------------------------------------------------------------------------------------------------------------------

            //myclass z1= new myclass();
            // z1.value = 20;
            // Console.WriteLine("value object1 first = "+z1.value);

            // myclass z2 = z1;
            // Console.WriteLine("value object2 first = " + z2.value);


            // z1.value = 80;

            // Console.WriteLine("value object1 second = " + z1.value);
            // Console.WriteLine("value object1 second = " + z2.value);

            //------------------------------------------------------------------------------------------------------------------------
            //Question3: What is the significance of reference equality in .NET?

            //	تحقق من نفس الكائن في الذاكرة , true فقط إذا نفس المرجع
            //يستخدم في هياكل البيانات مثل Dictionary, HashSet لتجنب تكرار نفس الكائن  

            //-----------------------------------------------------------------------------------------------------------------------------

            //string word = "hello";
            //Console.WriteLine(word);
            //Console.WriteLine("the hashcode before add = "+word.GetHashCode());
            //word = word + " Hi Willy";
            //Console.WriteLine(word);
            //Console.WriteLine("the hashcode after add = "+word.GetHashCode());

            //---------------------------------------------------------------------------------------------------------------------------------
            //Question: Why string is immutable in C# ? 
            // لانه اى تعديل على النص بينشأ متغير جديد داخل ال memory
            // ثابت وال original عشان يبقى امن وسهل فى المشاركه 
            //--------------------------------------------------------------------------------------------------------------------------------

            //StringBuilder sb = new StringBuilder();
            //sb.Append("Hi Willy");
            //Console.WriteLine("print= " + sb);
            //Console.WriteLine("hashcode before is="+sb.GetHashCode());
            //sb.Append(" welcome to my shop");
            //Console.WriteLine("print= " + sb);
            //Console.WriteLine("hashcode after is=" + sb.GetHashCode());

            //---------------------------------------------------------------------------------------------------------------------------
            //Question: How does StringBuilder address the inefficiencies of string concatenation?

            //in (string):اى عمليهconcatenation  بتؤدي الى:
            //create new string , نسخ المحتوى القديم +الجديد , memoryاستهلاك كتير ف ال
            //in (string bulders):
            //التعديل في نفس الكائن (Mutable) , الإضافة والتعديل تتم على نفس الكائن بدون إنشاء كائنات جديدة , قلل عدد الكائنات اللي بتنتج  فى الميمورى

            //--------------------------------------------------------------------------------------------------------------------------------------------

            //int num1;
            //int num2;

            //Console.Write("enter num1 = ");
            //int.TryParse(Console.ReadLine(), out num1);
            //Console.Write("enter num2 = ");
            //int.TryParse(Console.ReadLine(), out num2);
            //int sum=num1 + num2;

            //Console.WriteLine("sum="+num1+"+"+num2+"="+sum); //concatination

            //Console.WriteLine(String.Format("sum={0}+{1}={2}",num1,num2,sum)); //string formate

            //Console.WriteLine($"sum={num1}+{num2}={sum}"); //interpoleation


            //Console.WriteLine(num1==0  ? "invalid" : "valid"); //ternary opeartor
            //Console.WriteLine(num2== 0 ? "invalid" : "valid");

            //------------------------------------------------------------------------------------------------------------------------------------------------

            //Which string formatting method is most used and why?
            //-->string interpoleation $
            //because is readability , بتربط المتغير بمكانه مباشرة
           // مفيش خطر إنك تلخبط ترتيب { index} زي string.Format

           //-------------------------------------------------------------------------------------------------------------------------------------------
             
            StringBuilder sb=new StringBuilder("zeyad");
            Console.WriteLine("word before append: " + sb);
            sb.Append(" ayman");
            Console.WriteLine("word after append: " + sb);
            sb.Replace("ayman", " maghrabi");    
            Console.WriteLine("word after reblace: " + sb);
            sb.Insert(6,2372005);  //at index 6 add -->2372005
            Console.WriteLine("word after inser: " + sb);
            sb.Remove(6,sb.Length-6);     //remove from index 6 to end (sb.length-index)
            Console.WriteLine("word remove: " + sb);

            //------------------------------------------------------------------------------------------------------------------
            //

            //  string immutable --> أي تعديل على نص موجود ينشئ كائن جديد في الذاكرة),(هتكون عمليات نسخ كثيرة + استهلاك عالي للذاكره)ة)

            // StringBuilder mutable --> يمكن تعديل النص في نفس الكائن بدون إنشاء كائن جديد
            //ازاى بيشتغل داخليا
            //يحتوي على buffer داخلي ( linkedlist)
            // عندما تضيف نصوص:
            //إذا المساحة كافية --> يكتب مباشرة في الbuffer
            //إذا المساحة غير كافية --> buffer تلقائيًا يزيد حجم

            //نستخدم StringBuilder

            //عند وجود تعديلات كثيرة على النصوص

        





            Console.ReadLine();

























        }
    }
}
