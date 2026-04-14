//----------------------------------------------------------------------------------
//created 1:1 from FORTRAN 77 GOST R 8.769-2011 (translate ISO 12213-3:2006)
//  -- GOST R 8.769-2011 error sign CR555  CR117 !!!
//----------------------------------------------------------------------------------

namespace Sgerg88fortran
{
    public class GasComponent
    {
        public required string Name { get; set; }   //
        public double CO2 { get; set; }   // Х3: молярная доля СO2
        public double H2 { get; set; }  // Х5: молярная доля Н2
        public double RM { get; set; }   // RM: относительная плотность*
        public double HS { get; set; }  // HS: теплота сгорания МДж
    }
    public class PTcondition
    {
        public double P { get; set; }   // давление, бар
        public double TC { get; set; }  // температура, °C
    }
    public class Sgerg88blockData
    {
        // RBLOK
        public  double AMOL, HS;

        // XBLOK
        //| `EquivalentFuelGas`     | `X1`    |
        //| `Nitrogen`              | `X2`    |
        //| `CarbonDioxide`         | `X3`    |
        //| `Hydrogen`              | `X5`    |
        //| `AuxiliarySpeciesSeven` | `X7`    |

        public double X1, X2, X3, X11, X12, X13, X22, X23, X33;
        public  double X5, X7, X15, X17, X25, X55, X77;

        // MBLOK
        public  double GM1R0, GM1R1, GM2, GM3, GM5, GM7;
        public  double FA, FB, RL, T0, H5, H7, R;

        // BBLOK
        public  double[] BR11H0 = new double[3];
        public  double[] BR11H1 = new double[3];
        public  double[] BR11H2 = new double[3];
        public  double[] BR22 = new double[3];
        public  double[] BR23 = new double[3];
        public  double[] BR33 = new double[3];
        public  double[] BR15 = new double[3];
        public  double[] BR17 = new double[3];
        public  double[] BR55 = new double[3];
        public  double[] BR77 = new double[3];
        public  double B25;

        // CBLOK
        public  double[] CR111H0 = new double[3];
        public  double[] CR111H1 = new double[3];
        public  double[] CR111H2 = new double[3];
        public  double[] CR222 = new double[3];
        public  double[] CR223 = new double[3];
        public  double[] CR233 = new double[3];
        public  double[] CR333 = new double[3];
        public  double[] CR555 = new double[3];
        public  double[] CR117 = new double[3];

        // ZETA
        public  double Z12, Z13, Y12, Y13, Y123, Y115;
    }
    public class SGERG_88_GOST_R
    {
        private readonly Sgerg88blockData _bd;
        public SGERG_88_GOST_R()
        {
            _bd = new Sgerg88blockData();
            Init();
        }
        void Init()
        {

            _bd.BR11H0 = new[] { -0.425468, 0.286500e-2, -0.462073e-5 };
            _bd.BR11H1 = new[] { 0.877118e-3, -0.556281e-5, 0.881510e-8 };
            _bd.BR11H2 = new[] { -0.824747e-6, 0.431436e-8, -0.608319e-11 };

            _bd.BR22 = new[] { -0.144600d, 0.000740910d, -0.000000911950d };
            _bd.BR23 = new[] { -0.339693d, 0.00161176d, -0.00000204429d };

            _bd.BR33 = new[] { -0.868340d, 0.00403760d, -0.00000516570d };

            _bd.BR15 = new[] { -0.0521280d, 0.000271570d, -0.00000025d };
            _bd.BR17 = new[] { -0.0687290d, -0.00000239381d, 0.000000518195d };
            _bd.BR55 = new[] { -0.00110596d, 0.0000813385d, -0.0000000987220d };
            _bd.BR77 = new[] { -0.130820d, 0.000602540d, -0.000000644300d };
            _bd.B25 = 0.012;

            _bd.CR111H0 = new[] { -0.302488, 0.195861e-2, -0.316302e-5 };
            _bd.CR111H1 = new[] { 0.646422e-3, -0.422876e-5, 0.688157e-8 };
            _bd.CR111H2 = new[] { -0.332805e-6, 0.223160e-8, -0.367713e-11 };

            _bd.CR222 = new[] { 0.00784980, -0.0000398950, 0.0000000611870 };
            _bd.CR223 = new[] { 0.00552066, -0.0000168609, 0.0000000157169 };
            _bd.CR233 = new[] { 0.00358783, 0.00000806674, -0.0000000325798 };
            _bd.CR333 = new[] { 0.00205130, 0.0000348880, -0.0000000837030 };
            _bd.CR555 = new[] { 0.104711e-2, -0.364887e-5, 0.467095e-8 };     // In russ fortran error ! { ..., -.467095D-8 }
            _bd.CR117 = new[] { 0.736748e-2, -0.276578e-4, 0.343051e-7 };     // In russ fortran error ! { ..., -.343051D-7 }

            _bd.Z12 = 0.72d;
            _bd.Z13 = -0.865d;
            _bd.Y12 = 0.92d;
            _bd.Y13 = 0.92d;
            _bd.Y123 = 1.10d;
            _bd.Y115 = 1.2d;

            _bd.GM1R0 = -2.709328d;
            _bd.GM1R1 = 0.021062199d;
            _bd.GM2 = 28.0135d;
            _bd.GM3 = 44.010d;
            _bd.GM5 = 2.0159d;
            _bd.GM7 = 28.010d;

            _bd.FA = 22.414097d;
            _bd.FB = 22.710811d;
            _bd.RL = 1.292923d;
            _bd.T0 = 273.15d;
            _bd.H5 = 285.83d;
            _bd.H7 = 282.98d;   //AuxiliarySevenCombustionCorrection
            _bd.R = 0.0831451d;
        }

        public void Calculate(double X3_in, double HS_in, double RM, double X5_in, double P, double TC,
                                        out double Z, out double D, out double X2_out )
        {

            if (P < 0 || P > 120) throw new Exception("PRESSURE OUT OF RANGE");

            if (TC < -23 || TC > 65) throw new Exception("TEMPERATURE OUT OF RANGE");

            SGERG1(P, TC, X3_in, X5_in, HS_in, RM, out Z, out D, out X2_out);
        }
        
        //1 - calc param set #1
        void SGERG1(double P,double TC, double Q3, double Q5,double QM, double RM,  
            out double Z, out double D, out double Q2 )
        {
            // ===== COMMON /RBLOK =====
            _bd.HS = QM; //fortran BLOCK DATA

            // ===== INPUT =====
            _bd.X3 = Q3;    //СО2
            _bd.X5 = Q5;    //Н2

            // ===== CHECKS =====
            if (RM < 0.55 || RM > 0.90)
                throw new Exception("REL. MASS OUT OF RANGE");

            if (_bd.X3 < 0.0 || _bd.X3 > 0.30) throw new Exception("CO2 OUT OF RANGE");

            if (_bd.HS < 20.0 || _bd.HS > 48.0) throw new Exception("CALOR. VALUE OUT OF RANGE");

            if ((0.55 + 0.97 * _bd.X3 - 0.45 * _bd.X5) > RM) throw new Exception("CONFLICTING INPUT");

            // ===== PREP =====
            double SM = RM * _bd.RL;

            _bd.X7 = _bd.X5 * 0.0964d; //H2 * HydrogenToAuxiliarySevenMoleRatio

            _bd.X33 = _bd.X3 * _bd.X3;  //CarbonDioxideSquared
            _bd.X55 = _bd.X5 * _bd.X5;  //HydrogenSquared
            _bd.X77 = _bd.X7 * _bd.X7;  //AuxiliarySevenSquared

            double BEFF = -0.065d;  //effectiveSecondVirialGuess

            //Начальные приближения 1000 МДж · кмоль   !!!
            double H = 1000.0d;

            
            _bd.AMOL = 1.0d / (_bd.FA + BEFF);  //molarMassClosureFactor

            int K = 0;   // HS convergence
            int KK = 0;  // SM convergence

            double B11; 

            while (true)    //extern LOOP
            {
                while (true)    //inner LOOP
                {
                    // ===== 1. SMBER (update X1, X2) =====
                    SMBER(H, out double SMT1);  // -> fortran LABEl 1:
             
                    //абсолютная разница между расчетной плотностью газа при нормальных условиях ρn(u) и принятой плотностью
                    if (Math.Abs(SM - SMT1) > 1e-6)
                    {

                        SMBER(H + 1.0d, out double SMT2);
             
                        double DH = (SM - SMT1) / (SMT2 - SMT1);

                        H = H + DH; //уточненное значение молярной теплоты сгорания

                        KK++;

                        if (KK > 20) throw new Exception("NO CONVERGENCY#1"); //

                        continue;   //замена оригинал GOTO 1
                    }
                    break;          //выход из внутр

                }

                // ===== 2. MIX TERMS =====
                _bd.X11 = _bd.X1 * _bd.X1;
                _bd.X12 = _bd.X1 * _bd.X2;
                _bd.X13 = _bd.X1 * _bd.X3;
                _bd.X22 = _bd.X2 * _bd.X2;
                _bd.X23 = _bd.X2 * _bd.X3;
                _bd.X25 = _bd.X2 * _bd.X5;
                _bd.X15 = _bd.X1 * _bd.X5;
                _bd.X17 = _bd.X1 * _bd.X7;

                // ===== 3. BEFF =====
                B11BER(_bd.T0, H, out B11);

                BBER(_bd.T0, B11, out BEFF);

                // ===== 4. AMOL =====
                _bd.AMOL = 1.0d / (_bd.FA + BEFF);

                // ===== 5. HS CHECK =====
                double HSBER =
                    _bd.X1 * H * _bd.AMOL +
                    (_bd.X5 * _bd.H5 + _bd.X7 * _bd.H7) * _bd.AMOL;

                //абсолютная разность между измеренным значением высшей теплоты сгорания HS и ее расчетным значением
                if (Math.Abs(_bd.HS - HSBER) > 1e-4)
                {
                    K++;
                    if (K > 20)
                        throw new Exception("NO CONVERGENCY#2");

                    //сброс первой итерации (FORTRAN поведение)
                    KK = 0;
                    continue;   //замена оригинального  GOTO 1
                }
                break;
            }

            //

            //здесь уже получили конечные промежуточные значения для молярных концентраций xCH 
            //и молярной теплоты сгорания HCH.

            // ===== 6. FINAL CHECKS =====
            if (_bd.X2 < -0.01 || _bd.X2 > 0.5)
                throw new Exception("CALC. N2 OUT OF RANGE");

            if (_bd.X2 + _bd.X3 > 0.5)
                throw new Exception("N2 + CO2 OUT OF RANGE");

            if ((0.55 + 0.4 * _bd.X2 + 0.97 * _bd.X3 - 0.45 * _bd.X5) > RM)
                throw new Exception("CONFLICTING RESULT FOR N2");

            // ===== OUTPUT =====
            Q2 = _bd.X2;

            double T = TC + _bd.T0;   //перевод температуры из °C в Кельвины (K)

            B11BER(T, H, out B11);

            BBER(T, B11, out double B);
            CBER(T, H, out double C);

            ITER(P, T, B, C, out double V, out Z);

            D = 1.0d / V;
        }



        void SMBER(double H, out double SM)
        {
            double GM1 = _bd.GM1R0 + _bd.GM1R1 * H;

            _bd.X1 = (_bd.HS - (_bd.X5 * _bd.H5 + _bd.X7 * _bd.H7) * _bd.AMOL) / H / _bd.AMOL;
            _bd.X2 = 1.0 - _bd.X1 - _bd.X3 - _bd.X5 - _bd.X7;


            SM = (_bd.X1 * GM1 +
                  _bd.X2 * _bd.GM2 +
                  _bd.X3 * _bd.GM3 +
                  _bd.X5 * _bd.GM5 +
                  _bd.X7 * _bd.GM7) * _bd.AMOL;

        }

        void B11BER(double T, double H, out double B11)
        {
            double T2 = T * T;

            B11 =
                   _bd.BR11H0[0] + _bd.BR11H0[1] * T + _bd.BR11H0[2] * T2
                + (_bd.BR11H1[0] + _bd.BR11H1[1] * T + _bd.BR11H1[2] * T2) * H
                + (_bd.BR11H2[0] + _bd.BR11H2[1] * T + _bd.BR11H2[2] * T2) * H * H;

        }

        void BBER(double T, double B11, out double BEFF)
        {
            double T2 = T * T;

            double B22 = _bd.BR22[0] + _bd.BR22[1] * T + _bd.BR22[2] * T2;
            double B23 = _bd.BR23[0] + _bd.BR23[1] * T + _bd.BR23[2] * T2;

            double B33 = _bd.BR33[0] + _bd.BR33[1] * T + _bd.BR33[2] * T2;

            double B15 = _bd.BR15[0] + _bd.BR15[1] * T + _bd.BR15[2] * T2;
            double B55 = _bd.BR55[0] + _bd.BR55[1] * T + _bd.BR55[2] * T2;

            double B17 = _bd.BR17[0] + _bd.BR17[1] * T + _bd.BR17[2] * T2;
            double B77 = _bd.BR77[0] + _bd.BR77[1] * T + _bd.BR77[2] * T2;

            double BA13 = B11 * B33;//  B11 должен быть отрицательным !

            if (BA13 < 0.0)
            {
                throw new Exception("BBER -> BA13 < 0.0 NO SOLUTION");
            }


            double ZZZ = _bd.Z12 + (320.0 - T) * (320.0 - T) * 1.875e-5;  // T kelvin !

            BEFF =
                _bd.X11 * B11 +
                _bd.X12 * ZZZ * (B11 + B22) +
                2.0 * _bd.X13 * _bd.Z13 * Math.Sqrt(BA13) +

                _bd.X22 * B22 +
                2.0 * _bd.X23 * B23 +
                _bd.X33 * B33 +
                _bd.X55 * B55 +

                2.0 * _bd.X15 * B15 +
                2.0 * _bd.X25 * _bd.B25 +
                2.0 * _bd.X17 * B17 +
                _bd.X77 * B77;
        }
        void CBER(double T, double H, out double CEFF)
        {
            double T2 = T * T;

            double C111 =
                _bd.CR111H0[0] + _bd.CR111H0[1] * T + _bd.CR111H0[2] * T2
                + (_bd.CR111H1[0] + _bd.CR111H1[1] * T + _bd.CR111H1[2] * T2) * H
                + (_bd.CR111H2[0] + _bd.CR111H2[1] * T + _bd.CR111H2[2] * T2) * H * H;

            double C222 = _bd.CR222[0] + _bd.CR222[1] * T + _bd.CR222[2] * T2;
            double C223 = _bd.CR223[0] + _bd.CR223[1] * T + _bd.CR223[2] * T2;
            double C233 = _bd.CR233[0] + _bd.CR233[1] * T + _bd.CR233[2] * T2;
            double C333 = _bd.CR333[0] + _bd.CR333[1] * T + _bd.CR333[2] * T2;
            double C555 = _bd.CR555[0] + _bd.CR555[1] * T + _bd.CR555[2] * T2;
            double C117 = _bd.CR117[0] + _bd.CR117[1] * T + _bd.CR117[2] * T2;

            double CA112 = C111 * C111 * C222;
            double CA113 = C111 * C111 * C333;
            double CA122 = C111 * C222 * C222;
            double CA123 = C111 * C222 * C333;
            double CA133 = C111 * C333 * C333;
            double CA115 = C111 * C111 * C555;

            if (CA112 < 0)
            {
                throw new Exception("CBER -> NO SOLUTION");
            }
            if (CA113 < 0)
            {
                throw new Exception("CBER -> NO SOLUTION");
            }
            if (CA122 < 0)
            {
                throw new Exception("CBER -> NO SOLUTION");
            }
            if (CA123 < 0)
            {
                throw new Exception("CBER -> NO SOLUTION");
            }
            if (CA133 < 0)
            {
                throw new Exception("CBER -> NO SOLUTION");
            }
            if (CA115 < 0)
            {
                //CA115 = Double.MinValue;
                throw new Exception("CBER -> NO SOLUTION");
            }

            //D3REP = 1.0D0 / 3.0D0;  замена на корень кубический 

            CEFF =
                  _bd.X1 * _bd.X11 * C111
                + 3.0 * _bd.X11 * _bd.X2 * Math.Cbrt(CA112) * (_bd.Y12 + (T - 270.0) * 0.0013)
                + 3.0 * _bd.X11 * _bd.X3 * Math.Cbrt(CA113) * _bd.Y13
                + 3.0 * _bd.X1 * _bd.X15 * Math.Cbrt(CA115) * _bd.Y115
                + 3.0 * _bd.X1 * _bd.X22 * Math.Cbrt(CA122) * (_bd.Y12 + (T - 270.0) * 0.0013)
                + 6.0 * _bd.X1 * _bd.X2 * _bd.X3 * Math.Cbrt(CA123) * _bd.Y123
                + 3.0 * _bd.X1 * _bd.X33 * Math.Cbrt(CA133) * _bd.Y13
                + _bd.X22 * _bd.X2 * C222
                + 3.0 * _bd.X22 * _bd.X3 * C223
                + 3.0 * _bd.X2 * _bd.X33 * C233
                + _bd.X3 * _bd.X33 * C333
                + _bd.X5 * _bd.X55 * C555
                + 3.0 * _bd.X11 * _bd.X7 * C117;
        }

        void ITER(double P, double T, double B, double C, out double V, out double Z)
        {
            double RT = _bd.R * T;
            double RTP = RT / P;

            V = RTP + B;

            int KK = 0;


            while (true)    //fortran LOOP 5:
            {
                V = RTP * (1.0 + B / V + C / (V * V));

                KK++;

                if (KK > 20)    throw new Exception("NO CONVERGENCY#3");

                Z = 1.0 + B/V + C/(V * V);

                double PA = RT / V * Z;

                if (Math.Abs(PA - P) > 1e-5) continue;  //fortran  goto LABEL 5

                return;     //normal STOP
            }
        }

    }
}
