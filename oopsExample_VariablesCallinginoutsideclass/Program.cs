namespace oopsExample_VariablesCallinginoutsideclass
{
    internal class Program
    {//main method is entry point for program exceution in console application.
        static void Main(string[] args)
        {
            {
                //To access the class in outside we need to fallow  below steps
                //If it is a non static class .we need to create a object for that class to access non static memebers
                //===================CALLING NON STATIC VARIBLES AND METHODS======================
                //to access  normal methods(without static) in  outsideclass,we need to create a object
                //object creation syntax:classname objectname=new classname();
                //non static or instance method calling synatx:objectname.methodname();
                //non static or instance variable calling synatx:objectname.variablename;

                //this is the First way of creating object(Realtime use this way only)
                myclass mc = new myclass();//Good practise create a object at one line

                mc.employeeNumber = 1;//assign the data to non static variable after creating the object
                Console.WriteLine("this is non static variable data:" + mc.employeeNumber);//print the data of employeenumber
                mc.displayData();//calling the non static  method....

                //this is the second way of creating object(don't fallow secondway of creating object)
                myclass mc1;//mc1 is refrencevariable or objectname//here i am creating refrence variable for myclass.
                mc1 = new myclass();//in this line memory will be allocated to our object.

                mc1.displayData();
                //==================CALLING STATIC VARIABLES AND METHODS======================================
                //to access the static varibales or static methods in outside class,no need to create a object
                //static method calling syntax:classname.methodname();
                //static variable calling syntax:classname.variablename;

                myclass.CollegeName = "CBIT";//Reassiging the data to static varibale outside class
                Console.WriteLine("This is static variable data:" + myclass.CollegeName);
                myclass.displaystaticvariableData1();//calling the static method outside class
                Console.ReadLine();

            }
        }
    }
}
