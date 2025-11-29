using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuvorovDV_01_03
{
    public class Operator
    {
        public string Name { get; set; } // Название оператора
        public double CostPerMinute { get; set; } // Стоимость за 1 минуту
        public double Area { get; set; } // Площадь покрытия
        public virtual double Quality => Calc();
        public Operator()
        {

        }
        public Operator(string name, double costPerMinute, double area)
        {
            Name = name;
            CostPerMinute = costPerMinute;
            Area = area;
        }
        public virtual double Calc()
        {
            if (CostPerMinute <= 0)
                return 0;
            return 100 * Area / CostPerMinute;
        }
    }
}
