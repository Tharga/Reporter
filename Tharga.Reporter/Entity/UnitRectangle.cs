using System.Xml;
using Tharga.Reporter.Extensions;

namespace Tharga.Reporter.Entity;

public class UnitRectangle : IEquatable<UnitRectangle>
{
    private UnitValue? _bottom;
    private UnitValue? _height;
    private UnitValue? _left;

    private UnitValue? _right;
    private UnitValue? _top;

    private UnitValue? _width;

    public UnitValue? Left
    {
        get => _left;
        set
        {
            if (_right != null && _width != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values left, right and width can be set, the third one is calculated. Right ({0}) and width {1} has already been set.", _right.ToString(), _width.ToString()));
            }

            _left = value;
        }
    }

    public UnitValue? Top
    {
        get => _top;
        set
        {
            if (_bottom != null && _height != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values top, bottom and height can be set, the third one is calculated. Bottom ({0}) and height {1} has already been set.", _bottom.ToString(), _height.ToString()));
            }

            _top = value;
        }
    }

    public UnitValue? Right
    {
        get => _right;
        set
        {
            if (_left != null && _width != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values left, right and width can be set, the third one is calculated. Left ({0}) and width {1} has already been set.", _left.ToString(), _width.ToString()));
            }

            _right = value;
        }
    }

    public UnitValue? Bottom
    {
        get => _bottom;
        set
        {
            if (_top != null && _height != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values top, bottom and height can be set, the third one is calculated. Top ({0}) and height {1} has already been set.", _top.ToString(), _height.ToString()));
            }

            _bottom = value;
        }
    }

    public UnitValue? Width
    {
        get => _width;
        set
        {
            if (_left != null && _right != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values left, right and width can be set, the third one is calculated. Left ({0}) and right {1} has already been set.", _left.ToString(), _right.ToString()));
            }

            _width = value;
        }
    }

    public UnitValue? Height
    {
        get => _height;
        set
        {
            if (_top != null && _bottom != null && value != null)
            {
                throw new InvalidOperationException(string.Format("Only two of the values top, bottom and height can be set, the third one is calculated. Top ({0}) and bottom {1} has already been set.", _top.ToString(), _bottom.ToString()));
            }

            _height = value;
        }
    }

    internal UnitRectangle WithTop(UnitValue top)
    {
        var copy = (UnitRectangle)MemberwiseClone();
        copy.Top = top;
        return copy;
    }

    public bool Equals(UnitRectangle other)
    {
        if (other is null) return false;
        if (Left != other.Left) return false;
        if (Top != other.Top) return false;
        if (Right != other.Right) return false;
        if (Bottom != other.Bottom) return false;
        if (Width != other.Width) return false;
        if (Height != other.Height) return false;
        return true;
    }

    internal double GetLeft(double totalWidth)
    {
        if (_left != null)
        {
            return _left.Value.GetXUnitValue(totalWidth);
        }

        if (_right != null && _width != null)
        {
            return totalWidth - _width.Value.GetXUnitValue(totalWidth) - _right.Value.GetXUnitValue(totalWidth);
        }

        return 0;
    }

    internal double GetTop(double totalHeight)
    {
        if (_top != null)
        {
            return _top.Value.GetXUnitValue(totalHeight);
        }

        if (_bottom != null && _height != null)
        {
            throw new NotImplementedException();
        }

        return 0;
    }

    internal double GetRight(double totalWidth)
    {
        if (_right != null)
        {
            return _right.Value.GetXUnitValue(totalWidth);
        }

        if (_left != null && _width != null)
        {
            return totalWidth - (_left.Value.GetXUnitValue(totalWidth) + _width.Value.GetXUnitValue(totalWidth));
        }

        return 0;
    }

    internal double GetBottom(double totalHeight)
    {
        if (_bottom != null)
        {
            return _bottom.Value.GetXUnitValue(totalHeight);
        }

        if (_top != null && _height != null)
        {
            return totalHeight - (_top.Value.GetXUnitValue(totalHeight) + _height.Value.GetXUnitValue(totalHeight));
        }

        return 0;
    }

    internal double GetWidht(double totalWidth)
    {
        if (_width != null)
        {
            return _width.Value.GetXUnitValue(totalWidth);
        }

        if (_left != null && _right != null) //Left and right has been set
        {
            return totalWidth - _left.Value.GetXUnitValue(totalWidth) - _right.Value.GetXUnitValue(totalWidth);
        }

        if (_left != null) //Only left has been set
        {
            return totalWidth - _left.Value.GetXUnitValue(totalWidth);
        }

        if (_right != null) //Only right has been set
        {
            return totalWidth - _right.Value.GetXUnitValue(totalWidth);
        }

        return totalWidth;
    }

    internal double GetHeight(double totalHeight)
    {
        if (_height != null)
        {
            return _height.Value.GetXUnitValue(totalHeight);
        }

        if (_top != null && _bottom != null)
        {
            return totalHeight - _top.Value.GetXUnitValue(totalHeight) - _bottom.Value.GetXUnitValue(totalHeight);
        }

        if (_top != null)
        {
            return totalHeight - _top.Value.GetXUnitValue(totalHeight);
        }

        if (_bottom != null)
        {
            return totalHeight - _bottom.Value.GetXUnitValue(totalHeight);
        }

        return totalHeight;
    }

    public static bool operator ==(UnitRectangle a, UnitRectangle b)
    {
        if (a == (object)b) return true;
        if ((object)a == null || (object)b == null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(UnitRectangle a, UnitRectangle b)
    {
        if (a == (object)b) return false;
        if ((object)a == null || (object)b == null) return true;
        return !a.Equals(b);
    }

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((UnitRectangle)obj);
    }

    /// <summary>
    /// Returns a hash code built from the same values <see cref="Equals(UnitRectangle)"/> compares.
    /// </summary>
    public override int GetHashCode()
    {
        // The type defines ==/!= and overrides Equals but had no GetHashCode, so
        // equal rectangles produced different hash codes (CS0659/CS0661) and the
        // type misbehaved in any hash-based container.
        return HashCode.Combine(Left, Top, Right, Bottom, Width, Height);
    }

    internal XmlElement ToXme(string elementName = "Rect")
    {
        var xmd = new XmlDocument();
        var xme = xmd.CreateElement(elementName);

        if (Left != null)
        {
            xme.SetAttribute("Left", Left.Value.ToString());
        }

        if (Top != null)
        {
            xme.SetAttribute("Top", Top.Value.ToString());
        }

        if (Right != null)
        {
            xme.SetAttribute("Right", Right.Value.ToString());
        }

        if (Bottom != null)
        {
            xme.SetAttribute("Bottom", Bottom.Value.ToString());
        }

        if (Width != null)
        {
            xme.SetAttribute("Width", Width.Value.ToString());
        }

        if (Height != null)
        {
            xme.SetAttribute("Height", Height.Value.ToString());
        }

        return xme;
    }

    internal static UnitRectangle Load(XmlElement xme)
    {
        var rect = new UnitRectangle();

        var left = xme.Attributes["Left"];
        if (left != null)
        {
            rect.Left = UnitValue.Parse(left.Value);
        }

        var top = xme.Attributes["Top"];
        if (top != null)
        {
            rect.Top = UnitValue.Parse(top.Value);
        }

        var right = xme.Attributes["Right"];
        if (right != null)
        {
            rect.Right = UnitValue.Parse(right.Value);
        }

        var bottom = xme.Attributes["Bottom"];
        if (bottom != null)
        {
            rect.Bottom = UnitValue.Parse(bottom.Value);
        }

        var width = xme.Attributes["Width"];
        if (width != null)
        {
            rect.Width = UnitValue.Parse(width.Value);
        }

        var height = xme.Attributes["Height"];
        if (height != null)
        {
            rect.Height = UnitValue.Parse(height.Value);
        }

        return rect;
    }

    #region Constructors

    public UnitRectangle()
    {
        //Default value if not set is 0% for top, bottom, left and right. (100% for height and width)
    }

    internal UnitRectangle(UnitValue left, UnitValue top, UnitValue right, UnitValue bottom)
    {
        _left = left;
        _top = top;
        _right = right;
        _bottom = bottom;
    }

    #endregion
}