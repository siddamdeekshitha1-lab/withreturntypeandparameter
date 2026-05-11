using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace withreturntypeandparameter
{
    class ArthematicOperations
    {
        public int sum()
        {
            int a, b, c;
            a = 10;
            b = 20;
            c = a + b;
            return c;
        }
        public string sentance()
        {
            string aa, bb, cc, dd;
            aa= " Dear User..! Welcome  ";
            bb= "to";
            cc = "Methods";
            dd = aa + bb + cc;
            return dd;
        }
        public string Name()
        {
            string fname, lname, fullname;
            fname = "Deekshitha.";
            lname = "Janardhan";
            fullname = fname + lname;
            //Console.WriteLine("your first name is:" + fname);
            //Console.WriteLine("Your last name is:" + lname);
            return fullname;
        }
    }
    class Myclass
    {
        public int Sum(int a,int b)
        {
            int c;
            c = a + b;
            return c;
        }
        public string names(string fname,string lname)
        {
            string tname;
            tname = fname + lname;
            return tname;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ArthematicOperations obj= new ArthematicOperations();
            int result=obj.sum();
            Console.WriteLine("the sum of two numbers/return value=" + result);
            string sent=obj.sentance();
            Console.WriteLine("the complete sentance is:" + sent);
            string fullna=obj.Name();
            Console.WriteLine("your FullName is:" + fullna);
            Myclass num=new Myclass();
            int value = num.Sum(25, 25);
            Console.WriteLine("the returning value is:" + value);
            string nam=num.names("With parameters.","With Return values");
            Console.WriteLine("the returning name is=" + nam);
        }
    }
}
