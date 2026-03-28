using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Vehicle
    {
        private string _brand;
        private string _model;
        private int _year;

        public string Brand
        {
            get { return _brand; }
            set { _brand = value; }
        }






        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                if (value < 1900)
                    Console.WriteLine("Xeta: İl 1900-den kicik ola bilmez!");
                else
                    _year = value;
            }
        }

        public Vehicle(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public virtual string GetInfo()
        {
            return $"Marka: {Brand} | Model: {Model} | İl: {Year}";
        }
    }
}
