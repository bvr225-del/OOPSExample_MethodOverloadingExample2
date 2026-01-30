using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            operations obj = new operations();

           string res= obj.Add("hyderabad");
            Console.WriteLine(res);
           float res1= obj.Add(10.5f, 10.3f);
            Console.WriteLine(res1);
          string res2=obj.Add(10.5f, 10);
            Console.WriteLine(res2);
          int result=obj.Add(10, 10);
            Console.WriteLine(result);
         string result1=obj.Add(20, "hai");
            Console.WriteLine(result1);
           String result2=obj.Add("iam a string", "iam also string");
            Console.WriteLine(result2);
            int result3=obj.Add(10, 20, 30);
            Console.WriteLine(result3);

           string sample=obj.Add(10.5,10,10,10);
            Console.WriteLine(sample);
           int sample1=obj.Add(20, 20, 20, 20);
            Console.WriteLine(sample1);
        }
    }
}
