using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///Escape characters
            /// \t - tab
            /// \n  - new line
            /// \\ - \
            /// @"" prints verbatim- ignoring all escape characters
            /// 

            string path = "user\\docs\\Desktop\\po";

            Console.WriteLine(path);
            string newPath = @"user\\docs\\Desktop\\po";
            Console.WriteLine(newPath);

            Console.ReadLine();
        }
    }
}
