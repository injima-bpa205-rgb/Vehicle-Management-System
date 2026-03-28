using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Truck:Vehicle
    {
        private double _loadCapacity;

        public double LoadCapacity
        {
            get { return _loadCapacity; }
            set { _loadCapacity = value; }
        }

        public Truck(string brand, string model, int year, double loadCapacity)
            : base(brand, model, year)
        {
            LoadCapacity = loadCapacity;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"  Yuk: {LoadCapacity} ton";
        }

    }
}
