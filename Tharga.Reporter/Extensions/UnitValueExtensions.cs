using System.Globalization;
using System.Text.RegularExpressions;
using PdfSharp.Drawing;
using Tharga.Reporter.Entity;

namespace Tharga.Reporter.Extensions;

internal static class UnitValueExtensions
{
    private static readonly Regex _numberExpression = new("([-]|[.,]|[-.,]|[0-9])[0-9]*[.,]*[0-9]*");

    /// <summary>
    /// Reads a number followed by a unit, for example "2.5cm". The decimal separator is a point or a comma.
    /// </summary>
    public static UnitValue ToUnitValue(this string s)
    {
        //Cut numbers to the left, from unit to the right
        var collection = _numberExpression.Matches(s);

        if (collection.Count != 1) throw new InvalidOperationException(string.Format("Cannot parse {0}.", s));
        if (collection[0].Index != 0) throw new InvalidOperationException(string.Format("Cannot parse {0}.", s));

        var value = s.Substring(0, collection[0].Length).Replace(',', '.');
        if (!double.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var d)) throw new InvalidOperationException(string.Format("Cannot parse {0} to a double.", value));

        return new UnitValue(d, s.Substring(collection[0].Length).ToUnit());
    }

    /// <summary>
    /// The value in PDF points. A percentage is taken of <paramref name="totalValue"/>.
    /// </summary>
    public static double GetXUnitValue(this UnitValue item, double totalValue)
    {
        XUnit value;
        switch (item.Unit)
        {
            case UnitValue.EUnit.Millimeter:
                value = new XUnit(item.Value, XGraphicsUnit.Millimeter);
                break;
            case UnitValue.EUnit.Centimeter:
                value = new XUnit(item.Value, XGraphicsUnit.Centimeter);
                break;
            case UnitValue.EUnit.Inch:
                value = new XUnit(item.Value, XGraphicsUnit.Inch);
                break;
            case UnitValue.EUnit.Percentage:
                return item.Value / 100 * totalValue;
            case UnitValue.EUnit.Point:
                return item.Value;
            default:
                throw new InvalidOperationException(string.Format("Unknown unit {0}", item.Unit));
        }

        value.ConvertType(XGraphicsUnit.Point);
        return value.Value;
    }
}
