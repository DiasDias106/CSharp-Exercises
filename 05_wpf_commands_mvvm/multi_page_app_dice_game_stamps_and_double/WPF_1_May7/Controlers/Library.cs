using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_1_May7.Controlers
{
    public class Library
    {
        public static string exchangeStamps(int euros)
        {
            string answer = "";
            int s3 = 0, s5 = 0, quot, r;
            if (euros >= 8)
            {
                quot = euros / 8;
                r = euros % 8;
                switch (r)
                {
                    case 0: s3 = quot; s5 = quot; break;
                    case 1: s3 = quot + 2; s5 = quot - 1; break;
                    case 2: s3 = quot - 1; s5 = quot + 1; break;
                    case 3: s3 = quot + 1; s5 = quot; break;
                    case 4: s3 = quot + 3; s5 = quot - 1; break;
                    case 5: s3 = quot; s5 = quot + 1; break;
                    case 6: s3 = quot + 2; s5 = quot; break;
                    case 7: s3 = quot - 1; s5 = quot + 2; break;
                }
            }
            else
            {
                if (euros == 3) s3 = 1;
                else if (euros == 5) s5 = 1;
                else if (euros == 6) s3 = 2;
                else answer = "Amount returned ";
            }
            answer += $" S5::{s5} S3::{s3} ";
            return answer;
        }
    }
}
