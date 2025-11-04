using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperazioniComplessi
{

    public class NumeroComplesso
    {
        public double Reale { get; set; }
        public double Immaginario { get; set; }

        public NumeroComplesso(double reale, double immaginario)
        {
            Reale = reale;
            Immaginario = immaginario;
        }

        public override string ToString()
        {
            if (Immaginario < 0)
                return $"{Reale} - {Math.Abs(Immaginario)}i";
            else
                return $"{Reale} + {Immaginario}i";
        }

        public static NumeroComplesso operator +(NumeroComplesso a, NumeroComplesso b)
            => new NumeroComplesso(a.Reale + b.Reale, a.Immaginario + b.Immaginario);

        public static NumeroComplesso operator +(NumeroComplesso a, double b)
            => new NumeroComplesso(a.Reale + b, a.Immaginario);

        public static NumeroComplesso operator +(double a, NumeroComplesso b)
            => new NumeroComplesso(a + b.Reale, b.Immaginario);

        public static NumeroComplesso operator -(NumeroComplesso a, NumeroComplesso b)
            => new NumeroComplesso(a.Reale - b.Reale, a.Immaginario - b.Immaginario);

        public static NumeroComplesso operator -(NumeroComplesso a, double b)
            => new NumeroComplesso(a.Reale - b, a.Immaginario);

        public static NumeroComplesso operator -(double a, NumeroComplesso b)
            => new NumeroComplesso(a - b.Reale, -b.Immaginario);

        public static NumeroComplesso operator *(NumeroComplesso a, NumeroComplesso b)
            => new NumeroComplesso(a.Reale * b.Reale - a.Immaginario * b.Immaginario,
                                   a.Reale * b.Immaginario + a.Immaginario * b.Reale);

        public static NumeroComplesso operator *(NumeroComplesso a, double b)
            => new NumeroComplesso(a.Reale * b, a.Immaginario * b);

        public static NumeroComplesso operator *(double a, NumeroComplesso b)
            => new NumeroComplesso(a * b.Reale, a * b.Immaginario);

        public static NumeroComplesso operator /(NumeroComplesso a, NumeroComplesso b)
        {
            double denominatore = b.Reale * b.Reale + b.Immaginario * b.Immaginario;
            if (denominatore == 0)
                throw new DivideByZeroException();
            double reale = (a.Reale * b.Reale + a.Immaginario * b.Immaginario) / denominatore;
            double immag = (a.Immaginario * b.Reale - a.Reale * b.Immaginario) / denominatore;
            return new NumeroComplesso(reale, immag);
        }

        public static NumeroComplesso operator /(NumeroComplesso a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException();
            return new NumeroComplesso(a.Reale / b, a.Immaginario / b);
        }

        public static NumeroComplesso operator /(double a, NumeroComplesso b)
        {
            double denominatore = b.Reale * b.Reale + b.Immaginario * b.Immaginario;
            if (denominatore == 0)
                throw new DivideByZeroException();

            double reale = a * b.Reale / denominatore;
            double immag = -a * b.Immaginario / denominatore;
            return new NumeroComplesso(reale, immag);
        }

        public override bool Equals(object obj)
        {
            if (obj is NumeroComplesso nc)
                return Reale == nc.Reale && Immaginario == nc.Immaginario;
            return false;
        }
        public static bool operator ==(NumeroComplesso a, NumeroComplesso b)
            => a?.Equals(b) ?? b is null;

        public static bool operator !=(NumeroComplesso a, NumeroComplesso b)
            => !(a == b);
    }
}
