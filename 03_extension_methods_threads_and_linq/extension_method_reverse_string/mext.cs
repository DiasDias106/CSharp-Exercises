using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace extension_method
{
    static class Mentor
    {
        public static string reverse(this string input)
        {
            return new string(input.ToCharArray().Reverse().ToArray()); ;
        }
    }
}
