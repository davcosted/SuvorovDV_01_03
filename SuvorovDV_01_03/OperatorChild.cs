using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuvorovDV_01_03
{
    public class OperatorChild : Operator
    {
        public bool P { get; set; } // Наличие платы за каждое соединение
        public override double Quality => Calc();
        public OperatorChild(string name, double costPerMinute, double area, bool p) : base (name, costPerMinute, area)
        {
            P = p;
        }
        public override double Calc()
        {
            double q = base.Calc();
            if (P)
                return 0.5 * q;
            else
                return 2.5 * q;
        }
    }
}
