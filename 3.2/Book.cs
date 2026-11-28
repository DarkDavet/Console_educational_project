using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_educational_project._3._2
{
    internal class Book : Ihavemoney

    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public Book(string title, decimal price)
        {
            Title = title;
            Price = price;
        }

        public decimal Getmoney()
        {
            return Price;
        }
    }
}
