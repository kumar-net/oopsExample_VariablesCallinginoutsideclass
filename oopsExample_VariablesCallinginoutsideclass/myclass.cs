using System;
using System.Collections.Generic;
using System.Text;

namespace oopsExample_VariablesCallinginoutsideclass
{
    internal class myclass  //this is normal class or non static class
    {//in normal class we can create static variables and non static variables.

        public int employeeNumber;//non static variable  or fields 
        public static string CollegeName = "JNTU";//static variable or fields
        public void displayData()//non static method
        {//in non static method we can access static variables and non static variables
         //but in static method we can't access non static variables
            Console.WriteLine("employeeNumber is:" + employeeNumber);
            Console.WriteLine("Collegename is:" + CollegeName);
            //static variables we can access in normal/non static  method
        }
        public static void displaystaticvariableData1()//static method
        {//in non static method we can access static variables
         //but in static method we can't access non static variables.it will throw compiletime error.
         //Console.WriteLine("employeeNumber is:" + employeeNumber);//this line throw error
            Console.WriteLine("Collegename is:" + CollegeName);
        }
    }
}
