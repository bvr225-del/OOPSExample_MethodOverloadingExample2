using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample2
{
    internal class main_operation //parentclass
    {
        //method overloading not consider your returntype.(which return type you are giving it is not a mattaer)
        //overloading always follow one rule.
        //methodname is same  and parameters combination should be diffrent.same combination should not repeat.)
        //same combination should not reapeat eventhough if you are using inheritence.

        //overloading concept we can implement by using with inheritence or without inheritence we can implement
        public int Add(int num1, int num2, int num3, int num4)//this is int return type method
        {
            return (num1 + num2 + num3 + num4);
        }
        public string Add(double value1, int value2, int num3, int num4)//this is string return type method.
        {
            return (value1 + " " + value2 + "" + num3 + "" + num4);
        }
    }
}
