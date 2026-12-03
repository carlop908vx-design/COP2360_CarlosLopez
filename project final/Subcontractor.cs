using System;

namespace ContractorProject
{
    // The Subcontractor class inherits from the Contractor class
    public class Subcontractor : Contractor
    {
        // Fields
        private int shift;            // 1 = day shift, 2 = night shift
        private double hourlyPayRate;

        // Default constructor
        public Subcontractor() : base()
        {
            shift = 1;
            hourlyPayRate = 0;
        }

        // Constructor with parameters
        // name, number and startDate are sent to the Contractor constructor
        public Subcontractor(string name, int number, DateTime startDate, int shift, double hourlyPayRate)
            : base(name, number, startDate)
        {
            this.shift = shift;
            this.hourlyPayRate = hourlyPayRate;
        }

        // Accessor and mutator for shift
        public int Shift
        {
            get { return shift; }
            set { shift = value; }
        }

        // Accessor and mutator for hourly pay rate
        public double HourlyPayRate
        {
            get { return hourlyPayRate; }
            set { hourlyPayRate = value; }
        }

        // Calculates pay. Night shift (2) gets an extra 3%.
        public float ComputePay(double hoursWorked)
        {
            double pay = hoursWorked * hourlyPayRate;

            if (shift == 2)
            {
                pay = pay * 1.03;
            }

            return (float)pay;
        }
    }
}