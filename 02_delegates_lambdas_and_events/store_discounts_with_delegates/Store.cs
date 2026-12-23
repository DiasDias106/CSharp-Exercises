using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace store_discounts
{
    public delegate void pay(float input);
    internal class Store
    {
        public float Number { get; set; }
        public float Discount {  get; set; }
        public float New_value {  get; set; }

        public float applyDiscount(float Amount)
        {
            if(Amount <= 1000)
            {
                Discount = (Amount) * 0.3f;
                New_value = Amount - Discount;
                Console.WriteLine(Discount);
                Console.WriteLine(New_value);
            }
            else if(Amount > 1000 && Amount <= 1500)
            {
                Discount = (Amount) * 0.5f;
                New_value = Amount - Discount;
                Console.WriteLine(Discount);
                Console.WriteLine(New_value);
            }
            else
            {
                Discount = (Amount) * 0.7f;
                New_value = (Amount) - (Discount);
                Console.WriteLine(Discount);
                Console.WriteLine(New_value);
            }
            return New_value;
            
        }
    }
}
