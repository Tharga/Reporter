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
    public void A_column_with_a_specific_width_mode_and_no_width_is_rejected_when_added()
    {
        //Arrange
        var table = new Table();

        //Act
        var act = () => table.AddColumn("{A}", "A", widthMode: Table.WidthMode.Specific);

        //Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*specific*");
    }

    [Fact]
    public void A_column_with_a_specific_width_mode_and_no_width_is_rejected_when_loaded()
    {
        //Arrange
        var xme = new TableColumn { DisplayName = "A", WidthMode = Table.WidthMode.Specific }.ToXme();

        //Act
        var act = () => TableColumn.Load(xme);

        //Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*specific*");
    }

    [Fact]
    public void A_column_left_unset_has_the_defaults()
    {
        //Act
        var column = new TableColumn { DisplayName = "A" };

        //Assert
        column.Width.Should().BeNull();
        column.HideValue.Should().BeNull();
        column.WidthMode.Should().Be(Table.WidthMode.Auto);
        column.Align.Should().Be(Table.Alignment.Left);
        column.ToXme().HasAttribute("Width").Should().BeFalse();
        column.ToXme().HasAttribute("HideValue").Should().BeFalse();
    }
}
