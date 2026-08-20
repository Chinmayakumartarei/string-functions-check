using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        string name = "chinmaya kumar tarei";
        public void splitletters()
        {

            char[] str = name.ToCharArray();
            for (int i = 0; i < str.Length; i++)
            {
                Console.Write(str[i] + " ");
            }
        }
        public void reversesplitletters()
        {
            char[] str = name.ToCharArray();
            for (int i = str.Length - 1; i >= 0; i--)
            {
                Console.Write(str[i] + " ");
            }
        }
        public void splitWords()
        {
            string[] str = name.Split(' ');
            for (int i = 0; i < str.Length; i++)
            {
                Console.Write(str[i] + " ");
            }
        }
        public void reverceSplitWord()
        {
            string[] str = name.Split(' ');
            for (int i = 0; i < str.Length; i++)
            {
                for (int j = str[i].Length - 1; j >= 0; j--)
                {
                    Console.Write(str[i][j]);
                }
                Console.Write(" ");
            }
        }
        public void reverseWord()
        {
            string[] str = name.Split(' ');
            for (int i = str.Length - 1; i >= 0; i--)
            {
                Console.Write(str[i] + " ");
            }
        }
        public void reversewordreverseletter()
        {
            string[] str = name.Split(' ');
            for (int i = str.Length - 1; i >= 0; i--)
            {
                for (int j = str[i].Length - 1; j >= 0; j--)
                {
                    Console.Write(str[i][j]);
                }
                Console.Write(" ");
            }
        }


        public static void Main(string[] args)
        {
            Program p = new Program();
            p.reversewordreverseletter();
        }
    }
}
