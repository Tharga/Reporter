using AwesomeAssertions;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Entity.Util;
using Xunit;

namespace Tharga.Reporter.Tests.Serializing;

public class TableColumn_Tests
{
    [Fact]
    public void TableColumn_with_all_properties_set()
    {
        //Arrange
        var column = new TableColumn { DisplayName = "A", Width = "2cm", WidthMode = Table.WidthMode.Specific, Align = Table.Alignment.Left, HideValue = "***" };
        var xme = column.ToXme();

        //Act
        var other = TableColumn.Load(xme);

        //Assert
        other.Width.Should().Be(UnitValue.Parse("2cm"));
        other.Align.Should().Be(Table.Alignment.Left);
        other.DisplayName.Should().Be("A");
        other.HideValue.Should().Be("***");
        other.WidthMode.Should().Be(Table.WidthMode.Specific);
        other.ToXme().OuterXml.Should().Be(xme.OuterXml);
    }

    [Fact]
    public void A_column_with_a_specific_width_mode_needs_a_width()
    {
        //Act
        var act = () => new Table().AddColumn("{A}", "A", widthMode: Table.WidthMode.Specific);

        //Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*width*");
    }
}
