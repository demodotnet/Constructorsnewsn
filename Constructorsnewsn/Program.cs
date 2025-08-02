using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructorsnewsn
{
    class Employee
    {
        int eid;
        string ename;
        double esal;
        /*COnsrucotors: are mainly of two types.
         * 1)INstance or non static constructor
         * 2)Static constructor.
         * Instance constructor are once again classified into 
         * 1)Default constructor
         * 2)Parameterized constructor
         * 3)copy constructor
         * 4)private constructor.
         * 
         * Default constructor:
         * when ever we create an instance when it automatically calls is called
         * as Default constructor.
         * Default Constructor is once again classified into two types.
         * 1)System Defined Default constuctor
         * 2)User defined default construcor.
         * 
         * User Defined default constructor :
         * IT is used to define the values to the varibles by the
         * user
         * 
         */
        internal Employee()
        {
            eid = 101;
            ename = "ABC";
            esal = 25000;
        }
        //lets us write one method for displaying employee details
        internal void DisplayEmployee()
        {
            Console.WriteLine("Employee id is " + eid);
            Console.WriteLine("Employee name is "+ename);
            Console.WriteLine("Employee salary is  "+esal);
        } 
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp=new Employee();
            emp.DisplayEmployee();
        }
    }
}
