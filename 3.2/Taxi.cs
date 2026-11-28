using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_educational_project._3._2
{

    internal class Taxi : Ihavemoney
    {
    public double Distance {  get; set; }
    public Taxi(double distance)
        {  Distance = distance; }
        public decimal Getmoney()
        {
            return (decimal)(5 + (Distance * 1));
        }
    }
}
