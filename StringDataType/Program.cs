using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringDataType
{
    /*
     * In C#, a string is an object of the System.String class that represents a sequence of characters.
     * Strings are immuatable, meaning once created, their value cannot be change.
     * 
     * A string is a collection of char  objects stored as unicode characters.
     * The keyword string and the class name String are interchangeable (string is just a c# alias for
     * system.String)
     * Immuatability: Any modification(like concatenation or replacement) create a new string object intead
     * of chaning the original.
     * Property:
     * Length==>numnber of characters in the string.
     * Chars[index]==>access individual characters.
     * 
     * Methods:
     * ToUpper(),ToLower()==>Change user
     * SubString(start,lengnth)==>extract a part of a string.
     * Replace("old","new")-->replaces text
     * Contains("text")==>check if substring exists.
     * split('')==>breaks into array of words.
     * Trim()==>remove white spaces.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaring strings.
            string greetin = "Hello World";
            String name = "ABC";

            //accessing characters;
            Console.WriteLine(greetin[0]);
            //String length
            Console.WriteLine(greetin.Length);

            //Concatenation
            string message = greetin + " My name is " + name;
            Console.WriteLine(message);

            //Substring
            Console.WriteLine(greetin.Substring(6));

            //Replace
            Console.WriteLine(greetin.Replace("World", "C#"));
            Console.WriteLine(greetin.ToUpper());

            /*
             * String vs StringBuilder
             * 
             * String==>String is Immutable,best for small or infrequent modifcations.
             * 
             * StringBuilder:
             * System.Text.StringBuilder)
             * Mutable, efficient for repeated modifications (like loops, or dynamic text building).
             * 
             */

            StringBuilder sb = new StringBuilder("Hello");
            sb.Append(" World");
            Console.WriteLine(sb);



            
        }
    }
}
