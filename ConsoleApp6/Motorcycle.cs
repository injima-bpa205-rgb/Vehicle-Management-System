using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ConsoleApp6
{
    public class Motorcycle : Vehicle
    {
        private string _fuelType;
        private double _engineSize;

        public string FuelType
        {
            get { return _fuelType; }
            set { _fuelType = value; }
        }

        public double EngineSize
        {
            get { return _engineSize; }
            set { _engineSize = value; }
        }

        public Motorcycle(string brand, string model, int year, string fuelType, double engineSize)
            : base(brand, model, year)
        {
            FuelType = fuelType;
            EngineSize = engineSize;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"  Yanacaq: {FuelType}  Motor: {EngineSize}L";
        }
    }
}

    

   
