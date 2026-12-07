using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Days.Day7
{
    using System;
    using System.Numerics;

    internal readonly struct Rational : IComparable<Rational>, IEquatable<Rational>
    {
        public BigInteger Num { get; }
        public BigInteger Den { get; }

        public static readonly Rational Zero = new(0, 1);
        public static readonly Rational One = new(1, 1);

        public Rational(BigInteger num, BigInteger den)
        {
            if (den == 0)
                throw new DivideByZeroException("Le dénominateur d'un nombre rationnel ne peut pas être nul.");

            // Force le dénominateur à rester strictement positif
            if (den < 0)
            {
                num = -num;
                den = -den;
            }

            // Forme canonique de zéro : 0 / 1
            if (num == 0)
            {
                Num = 0;
                Den = 1;
                return;
            }

            // Réduction de la fraction via le PGCD
            BigInteger gcd = BigInteger.GreatestCommonDivisor(BigInteger.Abs(num), den);
            Num = num / gcd;
            Den = den / gcd;
        }

        public static Rational FromInt(BigInteger value) => new(value, 1);

        public bool IsZero => Num == 0;

        public long ToInt64Exact()
        {
            if (Den != 1)
                throw new InvalidOperationException($"La valeur {Num}/{Den} n'est pas un entier exact.");

            return (long)Num;
        }

        // Négation (-a)
        public static Rational operator -(Rational a) => new(-a.Num, a.Den);

        // Addition : a/b + c/d = (ad + bc) / bd
        public static Rational operator +(Rational a, Rational b) =>
            new(a.Num * b.Den + b.Num * a.Den, a.Den * b.Den);

        // Soustraction : a/b - c/d = (ad - bc) / bd
        public static Rational operator -(Rational a, Rational b) =>
            new(a.Num * b.Den - b.Num * a.Den, a.Den * b.Den);

        // Multiplication : (a/b) * (c/d) = (ac) / (bd)
        public static Rational operator *(Rational a, Rational b) =>
            new(a.Num * b.Num, a.Den * b.Den);

        // Division : (a/b) / (c/d) = (ad) / (bc)
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.Num == 0)
                throw new DivideByZeroException("Division par un rationnel nul.");

            return new(a.Num * b.Den, a.Den * b.Num);
        }

        public int CompareTo(Rational other) =>
            (Num * other.Den).CompareTo(other.Num * Den);

        public bool Equals(Rational other) =>
            Num == other.Num && Den == other.Den;

        public override bool Equals(object? obj) =>
            obj is Rational other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(Num, Den);

        public static bool operator ==(Rational left, Rational right) => left.Equals(right);
        public static bool operator !=(Rational left, Rational right) => !left.Equals(right);

        public override string ToString() => Den == 1 ? Num.ToString() : $"{Num}/{Den}";
    }
}
