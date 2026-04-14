using Sgerg88fortran;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SGERG_88_ConsoleApp
{
    class Program
    {
        public static void Main()
        {
            var gases = new List<GasComponent>
        {
            new GasComponent
            {
                Name = "Газ 1",
                CO2 = 0.006,
                H2 = 0.0,
                RM = 0.581,
                HS = 40.66
            },
            new GasComponent
            {
                Name = "Газ 2",
                CO2 = 0.005,
                H2 = 0.0,
                RM = 0.609,
                HS = 40.62
            },
            new GasComponent
            {
                Name = "Газ 3",
                CO2 = 0.015,
                H2 = 0.0,
                RM = 0.650,
                HS = 43.53
            },
            new GasComponent
            {
                Name = "Газ 4",
                CO2 = 0.016,
                H2 = 0.095,
                RM = 0.599,
                HS = 34.16
            },
            new GasComponent
            {
                Name = "Газ 5",
                CO2 = 0.076,
                H2 = 0.0,
                RM = 0.686,
                HS = 36.64
            },
            new GasComponent
            {
                Name = "Газ 6",
                CO2 = 0.011,
                H2 = 0.0,
                RM = 0.644,
                HS = 36.58
            }
};
            var conditions = new List<PTcondition>
        {
            new PTcondition { P = 60,  TC = -3.15 },
            new PTcondition { P = 60,  TC =  6.85 },
            new PTcondition { P = 60,  TC = 16.85 },
            new PTcondition { P = 60,  TC = 36.85 },
            new PTcondition { P = 60,  TC = 56.85 },

            new PTcondition { P = 120, TC = -3.15 },
            new PTcondition { P = 120, TC =  6.85 },
            new PTcondition { P = 120, TC = 16.85 },
            new PTcondition { P = 120, TC = 36.85 },
            new PTcondition { P = 120, TC = 56.85 }
        };

            //комбинация входов теста
            //var i = 0;  //gas 1 - 6
            //var j = 0;  //conditions 1 - 10
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Test(gases, conditions, i, j);
                }
            }
        }

        private static void Test(List<GasComponent> gases, List<PTcondition> conditions, int i, int j)
        {
            Console.Write($"Start Gerg-88 calc: {gases[i].Name} : P= {conditions[j].P} бар | T= {conditions[j].TC} грд.С -> ");

            var _sgerg = new SGERG_88_GOST_R();

            _sgerg.Calculate(
                X3_in: gases[i].CO2,
                HS_in: gases[i].HS,
                RM: gases[i].RM,
                X5_in: gases[i].H2,

                P: conditions[j].P,
                TC: conditions[j].TC,

                out double Z,
                out double D,
                out double x2
            );


            Console.WriteLine($" Z={Z} D={D}");
        }
    }
}



