using System;

namespace ContractorProject
{
    // The Contractor class stores basic information about a contractor
    public class Contractor
    {
        // Fields
        private string name;
        private int number;
        private DateTime startDate;

        // Default constructor
        public Contractor()
        {
            name = "";
            number = 0;
            startDate = DateTime.Today;
        }

        // Constructor with parameters
        public Contractor(string name, int number, DateTime startDate)
        {
            this.name = name;
            this.number = number;
            this.startDate = startDate;
        }

        // Accessor and mutator for name
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Accessor and mutator for number
        public int Number
        {
            get { return number; }
            set { number = value; }
        }

        // Accessor and mutator for start date
        public DateTime StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }
    }
}