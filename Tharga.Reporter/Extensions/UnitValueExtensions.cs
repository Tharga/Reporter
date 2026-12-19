using System.Globalization;
using System.Text.RegularExpressions;
using PdfSharp.Drawing;
using Tharga.Reporter.Entity;

namespace Tharga.Reporter.Extensions;

internal static class UnitValueExtensions
{
    private static readonly Regex NumberPart = new("([-]|[.,]|[-.,]|[0-9])[0-9]*[.,]*[0-9]*");

    internal static UnitValue ToUnitValue(this string s)
    {
        var matches = NumberPart.Matches(s);
        if (matches.Count != 1 || matches[0].Index != 0)
        {
            throw new InvalidOperationException($"Cannot parse {s}.");
        }

        var number = s.Substring(0, matches[0].Length).Replace(',', '.');
        if (!double.TryParse(number, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
        {
            throw new InvalidOperationException($"Cannot parse {number} to a double.");
        }

        return new UnitValue(value, s.Substring(matches[0].Length).ToUnit());
    }

    internal static double GetXUnitValue(this UnitValue unitValue, double totalValue)
    {
        XGraphicsUnit graphicsUnit;
        switch (unitValue.Unit)
        {
            case UnitValue.EUnit.Millimeter:
                graphicsUnit = XGraphicsUnit.Millimeter;
                break;
            case UnitValue.EUnit.Centimeter:
                graphicsUnit = XGraphicsUnit.Centimeter;
                break;
            case UnitValue.EUnit.Inch:
                graphicsUnit = XGraphicsUnit.Inch;
                break;
            case UnitValue.EUnit.Percentage:
                return unitValue.Value / 100 * totalValue;
            case UnitValue.EUnit.Point:
                return unitValue.Value;
            default:
                throw new InvalidOperationException($"Unknown unit {unitValue.Unit}");
        }

        var value = new XUnit(unitValue.Value, graphicsUnit);
        value.ConvertType(XGraphicsUnit.Point);
        return value.Value;
    }
}
