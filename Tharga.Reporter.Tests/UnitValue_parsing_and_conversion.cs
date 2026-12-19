using AwesomeAssertions;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Extensions;
using Xunit;

namespace Tharga.Reporter.Tests;

public class UnitValue_parsing_and_conversion
{
    [Theory]
    [InlineData("10", 10, UnitValue.EUnit.Point)]
    [InlineData("10px", 10, UnitValue.EUnit.Point)]
    [InlineData("12pt", 12, UnitValue.EUnit.Point)]
    [InlineData("12 PT", 12, UnitValue.EUnit.Point)]
    [InlineData("50%", 50, UnitValue.EUnit.Percentage)]
    [InlineData("2mm", 2, UnitValue.EUnit.Millimeter)]
    [InlineData("2cm", 2, UnitValue.EUnit.Centimeter)]
    [InlineData("1in", 1, UnitValue.EUnit.Inch)]
    [InlineData("1inch", 1, UnitValue.EUnit.Inch)]
    [InlineData("1,5cm", 1.5, UnitValue.EUnit.Centimeter)]
    [InlineData("-1.5cm", -1.5, UnitValue.EUnit.Centimeter)]
    [InlineData("2 CM", 2, UnitValue.EUnit.Centimeter)]
    public void A_value_with_a_unit_is_parsed(string input, double value, UnitValue.EUnit unit)
    {
        //Act
        var result = UnitValue.Parse(input);

        //Assert
        result.Value.Should().Be(value);
        result.Unit.Should().Be(unit);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("cm2")]
    [InlineData("2xy")]
    public void A_value_that_cannot_be_parsed_throws(string input)
    {
        //Act
        var act = () => UnitValue.Parse(input);

        //Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void TryParse_reports_success_and_failure()
    {
        //Act
        var ok = UnitValue.TryParse("2cm", out var parsed);
        var failed = UnitValue.TryParse("abc", out var fallback);

        //Assert
        ok.Should().BeTrue();
        parsed.Should().Be(UnitValue.Parse("2cm"));
        failed.Should().BeFalse();
        fallback.Should().Be(UnitValue.Parse("0"));
    }

    [Theory]
    [InlineData("1in", 0, 72)]
    [InlineData("2.54cm", 0, 72)]
    [InlineData("25.4mm", 0, 72)]
    [InlineData("10", 0, 10)]
    [InlineData("72pt", 0, 72)]
    [InlineData("50%", 200, 100)]
    public void A_value_is_converted_to_points(string input, double total, double points)
    {
        //Act
        var result = UnitValue.Parse(input).GetXUnitValue(total);

        //Assert
        result.Should().BeApproximately(points, 0.0001);
    }

    [Fact]
    public void A_value_round_trips_through_its_string_form()
    {
        //Arrange
        var value = UnitValue.Parse("1.25cm");

        //Act
        string text = value;
        UnitValue other = text;

        //Assert
        text.Should().Be("1.25cm");
        other.Should().Be(value);
    }
}
