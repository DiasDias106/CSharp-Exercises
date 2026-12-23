using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stamps
{
    internal class Library
    {
        int[] number = new int[6] { 1, 2, 3, 4, 5, 6 };

        internal static int[]Stamps(int euros)
        {
            int quot, r;
            int[] answer = new int[2] { 0, 0 };
            if (euros >= 8)
            {
                quot = euros / 8;
                r = quot / 8;
                switch (r)
                {
                    case 0: answer[0] = quot; answer[1] = quot;break;
                    case 1: answer[0] = quot + 2; answer[1] = quot - 1; break;
                    case 2: answer[0] = quot -1 ; answer[1] = quot +1; break;
                    case 3: answer[0] = quot +1; answer[1] = quot; break;
                    case 4: answer[0] = quot +3; answer[1] = quot-1; break;
                    case 5: answer[0] = quot; answer[1] = quot+1; break;
                    case 6: answer[0] = quot+2; answer[1] = quot-1; break;
                    case 7: answer[0] = quot-1; answer[1] = quot+2; break;
                }

            }
            else
            {
                if(euros == 3) { answer[0] = 1; answer[1] = 0; }
                else if(euros == 5) { answer[0] = 0; answer[1] = 1; }
                else if (euros == 6) { answer[0] = 2; answer[1] = 0; }
                else { Console.WriteLine("amount returned"); }
            }
            return answer;
        }
        }

    }
