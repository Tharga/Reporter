using System.Xml;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Extensions;

namespace Tharga.Reporter.Entity.Util;

internal class TableColumn
{
    public string DisplayName { get; init; }
    public UnitValue? Width { get; init; }
    public Table.WidthMode WidthMode { get; init; } = Table.WidthMode.Auto;
    public Table.Alignment Align { get; init; } = Table.Alignment.Left;
    public string HideValue { get; init; }

    internal void Validate()
    {
        if (Width == null && WidthMode == Table.WidthMode.Specific) throw new InvalidOperationException("When not assigning a specific value for width the width mode cannot be set to specific.");
    }

    internal XmlElement ToXme()
    {
        var xmd = new XmlDocument();
        var xme = xmd.CreateElement(GetType().ToShortTypeName());

        xme.SetAttribute("DisplayName", DisplayName);
        xme.SetAttribute("Align", Align.ToString());
        if (HideValue != null)
        {
            xme.SetAttribute("HideValue", HideValue);
        }

        if (Width != null)
        {
            xme.SetAttribute("Width", Width.Value.ToString());
        }

        xme.SetAttribute("WidthMode", WidthMode.ToString());

        return xme;
    }

    internal static TableColumn Load(XmlElement xme)
    {
        var displayName = GetRequiredAttribute(xme, "DisplayName");
        var align = (Table.Alignment)Enum.Parse(typeof(Table.Alignment), GetRequiredAttribute(xme, "Align"));

        string hideValue = null;
        if (xme.Attributes["HideValue"] != null)
        {
            hideValue = xme.Attributes["HideValue"].Value;
        }

        UnitValue? width = null;
        if (xme.Attributes["Width"] != null)
        {
            width = UnitValue.Parse(xme.Attributes["Width"].Value);
        }

        var widthMode = (Table.WidthMode)Enum.Parse(typeof(Table.WidthMode), GetRequiredAttribute(xme, "WidthMode"));

        var tableColumn = new TableColumn
        {
            DisplayName = displayName,
            Width = width,
            WidthMode = widthMode,
            Align = align,
            HideValue = hideValue
        };
        tableColumn.Validate();
        return tableColumn;
    }

    private static string GetRequiredAttribute(XmlElement xme, string name)
    {
        return xme.Attributes[name]?.Value ?? throw new InvalidOperationException($"The {xme.Name} element has no {name} attribute.");
    }
}