using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lesson_17
{
    internal class Account<T>
    {
        private T Number { get; set; }
        private double Saldo { get; set; }
        private string Owner { get; set; }

        public Account(T number, double saldo, string owner)
        {
            Number = number;
            Saldo = saldo;
            Owner = owner;
        }

        public string GetInfo()
        {
            return $"{Number} {Saldo} {Owner}";
        }

    }
}
