using System;

namespace EcoGrid
{
    // --- Base Class ---
    class PowerSource
    {
        private string sourceID;
        private double baseOutput;

        public string SourceID
        {
            get { return sourceID; }
            set { sourceID = value; }
        }

        public double BaseOutput
        {
            get { return baseOutput; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("  BaseOutput cannot be negative");
                baseOutput = value;
            }
        }

        public virtual void GenerateReport()
        {
            // Base class minimal report
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  SourceID | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{SourceID}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  BaseOutput | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{BaseOutput}");

            Console.ResetColor();
        }
    }

    // --- Subclass: SolarPanel ---
    class SolarPanel : PowerSource
    {
        private double sunlightPercent;

        public double SunlightPercent
        {
            get { return sunlightPercent; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("  Sunlight percent cannot be negative");
                sunlightPercent = value;
            }
        }

        public SolarPanel(string id, double output, double sunlight)
        {
            SourceID = id;
            BaseOutput = output;
            SunlightPercent = sunlight;
        }

        public override void GenerateReport()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  SolarPanel ID | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{SourceID}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  BaseOutput | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{BaseOutput}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  SunlightPercent | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{SunlightPercent}%");

            Console.ResetColor();
        }

        public void GenerateReport(bool detailed)
        {
            if (detailed)
            {
                Console.WriteLine("\n  --- DETAILED SOLAR PANEL REPORT ---");
                GenerateReport();
            }
            else
            {
                GenerateReport();
            }
        }
    }

    // --- Subclass: WindTurbine ---
    class WindTurbine : PowerSource
    {
        private double windSpeed;

        public double WindSpeed
        {
            get { return windSpeed; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("  Wind speed cannot be negative");
                windSpeed = value;
            }
        }

        public WindTurbine(string id, double output, double speed)
        {
            SourceID = id;
            BaseOutput = output;
            WindSpeed = speed;
        }

        public override void GenerateReport()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  WindTurbine ID | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{SourceID}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  BaseOutput | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{BaseOutput}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  WindSpeed | ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{WindSpeed} km/h");

            Console.ResetColor();
        }

        public void GenerateReport(bool detailed)
        {
            if (detailed)
            {
                Console.WriteLine("\n  --- DETAILED WIND TURBINE REPORT ---");
                GenerateReport();
            }
            else
            {
                GenerateReport();
            }
        }
    }

    // --- Program ---
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("  ===== ECO-GRID ENERGY DISTRIBUTOR REPORT =====\n");

            try
            {
                // Create objects
                SolarPanel sp1 = new SolarPanel("SP01", 1000, 75);
                WindTurbine wt1 = new WindTurbine("WT01", 1500, 30);

                // Generate reports
                sp1.GenerateReport();       // summary
                sp1.GenerateReport(true);   // detailed
                wt1.GenerateReport();       // summary
                wt1.GenerateReport(true);   // detailed

                // Trigger exception (uncomment to test)
                // sp1.SunlightPercent = -10;
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Error: " + ex.Message);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Unexpected error: " + ex.Message);
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("  \n  System Shutdown");
            }
        }
    }
}