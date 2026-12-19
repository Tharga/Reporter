using System.Diagnostics;
using System.Globalization;
using Tharga.Reporter.Extensions;

namespace Tharga.Reporter.Entity;

public struct UnitValue : IEquatable<UnitValue>
{
    public enum EUnit
    {
        Point,
        Inch,
        Millimeter,
        Centimeter,
        Percentage
    }

    internal double Value { get; }

    internal EUnit Unit { get; }

    #region Constructors

    internal UnitValue(double value, EUnit unit)
    {
        Value = value;
        Unit = unit;
    }

    #endregion

    #region Factory

    public static bool TryParse(string s, out UnitValue result)
    {
        result = new UnitValue(0, EUnit.Point);
        try
        {
            result = s.ToUnitValue();
            return true;
        }
        catch (InvalidOperationException exp)
        {
            Trace.TraceWarning(exp.Message);
            return false;
        }
    }

    public static UnitValue Parse(string s)
    {
        return s.ToUnitValue();
    }

    #endregion

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        return obj is UnitValue && Equals((UnitValue)obj);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (Value.GetHashCode() * 397) ^ (int)Unit;
        }
    }

    public bool Equals(UnitValue other)
    {
        return Value.Equals(other.Value) && Unit == other.Unit;
    }

    public new string ToString()
    {
        return string.Format("{0}{1}", Value.ToString("0.####").Replace(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, "."), Unit.ToShortString());
    }

    #region Operators

    public static UnitValue operator -(UnitValue a, UnitValue b)
    {
        if (a.Unit == EUnit.Percentage && b.Unit != EUnit.Percentage) throw new InvalidOperationException("Cannot use operators when the unit is in percentage, if not both values are in percentage.");
        if (a.Unit != EUnit.Percentage && b.Unit == EUnit.Percentage) throw new InvalidOperationException("Cannot use operators when the unit is in percentage, if not both values are in percentage.");

        if (a.Unit == b.Unit)
        {
            return new UnitValue(a.Value - b.Value, a.Unit);
        }

        return new UnitValue(a.GetXUnitValue(0) - b.GetXUnitValue(0), EUnit.Point);
    }

    public static UnitValue operator +(UnitValue a, UnitValue b)
    {
        if (a.Unit == EUnit.Percentage && b.Unit != EUnit.Percentage) throw new InvalidOperationException("Cannot use operators when the unit is in percentage, if not both values are in percentage.");
        if (a.Unit != EUnit.Percentage && b.Unit == EUnit.Percentage) throw new InvalidOperationException("Cannot use operators when the unit is in percentage, if not both values are in percentage.");

        if (a.Unit == b.Unit)
        {
            return new UnitValue(a.Value + b.Value, a.Unit);
        }

        return new UnitValue(a.GetXUnitValue(0) + b.GetXUnitValue(0), EUnit.Point);
    }

    // UnitValue is a struct, so the reference and null checks these operators
    // used to make were dead code: boxing a value type never yields null, and
    // boxing both operands never yields the same reference. Both paths already
    // fell through to Equals, so this is equivalent and avoids the boxing.
    public static bool operator ==(UnitValue a, UnitValue b) => a.Equals(b);

    public static bool operator !=(UnitValue a, UnitValue b) => !a.Equals(b);

    #endregion

    public static implicit operator string(UnitValue item)
    {
        return item.ToString();
    }

    public static implicit operator UnitValue(string item)
    {
        return Parse(item);
    }
}