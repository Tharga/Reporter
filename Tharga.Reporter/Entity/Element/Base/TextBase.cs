using System.Xml;
using PdfSharp.Drawing;
using Tharga.Reporter.Entity.Element.Extensions;
using Tharga.Reporter.Entity.Util;
using Tharga.Reporter.Interface;

namespace Tharga.Reporter.Entity.Element.Base;

public abstract class TextBase : SinglePageAreaElement
{
    public enum Alignment
    {
        Left,
        Right
    }

    private readonly Alignment _defaultTextAlignmen = Alignment.Left;

    private Font _font;
    private string _fontClass;
    private Alignment? _textAlignment;

    public Font Font
    {
        get => _font ??= new Font();
        set
        {
            if (!string.IsNullOrEmpty(_fontClass)) throw new InvalidOperationException("Cannot set both Font and FontClass. FontClass has already been set.");
            _font = value;
        }
    }

    public string FontClass
    {
        get => _fontClass ?? string.Empty;
        set
        {
            if (_font?.HasAnyValue == true) throw new InvalidOperationException("Cannot set both Font and FontClass. Font has already been set.");
            _fontClass = value;
        }
    }

    public Alignment TextAlignment
    {
        get => _textAlignment ?? _defaultTextAlignmen;
        set => _textAlignment = value;
    }

    internal override void Render(IRenderData renderData)
    {
        if (IsNotVisible(renderData)) return;

        var bounds = GetBounds(renderData);

        var elementFont = _font.Resolve(_fontClass, renderData.Section);
        var font = new XFont(elementFont.GetName(renderData.Section), elementFont.GetSize(renderData.Section), elementFont.GetStyle(renderData.Section));
        var brush = new XSolidBrush(elementFont.GetColor(renderData.Section).ToXColor());

        var text = GetValue(renderData.DocumentData, renderData.PageNumberInfo);
        var textSize = renderData.Graphics.MeasureString(text, font, XStringFormats.TopLeft);
        if (text.EndsWith(Environment.NewLine))
        {
            textSize = renderData.Graphics.MeasureString(text + ".", font, XStringFormats.TopLeft);
        }

        var offset = 0D;
        if (TextAlignment == Alignment.Right)
        {
            // The visible text is aligned to the edge. Trailing spaces are drawn after it.
            var visibleText = text.TrimEnd(' ');
            offset = bounds.Width - (visibleText.Length == text.Length ? textSize : renderData.Graphics.MeasureString(visibleText, font, XStringFormats.TopLeft)).Width;
        }

        renderData.ElementBounds = new XRect(bounds.Left + offset, bounds.Y, textSize.Width, textSize.Height);

        if (renderData.IncludeBackground || !IsBackground)
        {
            if (renderData.PageNumberInfo.TotalPages == null)
            {
                throw new InvalidOperationException("The prerendering step did not set the number of total pages!");
            }

            var lines = text.Split(Environment.NewLine.ToCharArray());
            double lineOffset = 0;
            foreach (var line in lines)
            {
                var elementBounds = new XRect(renderData.ElementBounds.X, renderData.ElementBounds.Y + lineOffset, renderData.ElementBounds.Width, renderData.ElementBounds.Height - lineOffset);
                renderData.Graphics.DrawString(line, font, brush, elementBounds, XStringFormats.TopLeft);
                lineOffset += renderData.Graphics.MeasureString(line, font).Height;
            }

            if (renderData.DebugData != null)
            {
                renderData.Graphics.DrawRectangle(renderData.DebugData.Pen, new XRect(renderData.ElementBounds.Left, renderData.ElementBounds.Top, textSize.Width, textSize.Height));
            }
        }
    }

    protected abstract string GetValue(IDocumentData documentData, PageNumberInfo pageNumberInfo);

    protected override void AppendData(XmlElement xme)
    {
        base.AppendData(xme);

        var xmlAlignment = xme.Attributes["Alignment"];
        if (xmlAlignment != null)
        {
            TextAlignment = (Alignment)Enum.Parse(typeof(Alignment), xmlAlignment.Value);
        }

        foreach (XmlElement child in xme)
        {
            switch (child.Name)
            {
                case "Font":
                    _font = Font.Load(child);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(string.Format("Unknown subelement {0} to text base.", child.Name));
            }
        }

        var xmlFontClass = xme.Attributes["FontClass"];
        if (xmlFontClass != null)
        {
            FontClass = xmlFontClass.Value;
        }
    }

    internal override XmlElement ToXme()
    {
        var xme = base.ToXme();

        if (_textAlignment != null)
        {
            xme.SetAttribute("Alignment", _textAlignment.ToString());
        }

        if (_font?.HasAnyValue == true)
        {
            var fontXme = _font.ToXme();
            var importedFont = xme.OwnerDocument.ImportNode(fontXme, true);
            xme.AppendChild(importedFont);
        }

        if (_fontClass != null)
        {
            xme.SetAttribute("FontClass", _fontClass);
        }

        return xme;
    }
}