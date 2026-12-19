using AwesomeAssertions;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Extensions;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

public class When_parsing_a_value_with_trailing_spaces
{
    [Theory]
    [InlineData("Choose ", "Choose ")]
    [InlineData("A  ", "A  ")]
    [InlineData("   ", "   ")]
    public void Spaces_written_in_the_value_are_kept(string input, string expected)
    {
        //Act
        var result = input.ParseValue(null, null);

        //Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Spaces_written_after_a_placeholder_are_kept()
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add("Word", "Choose");

        //Act
        var result = "{Word} ".ParseValue(documentData, null);

        //Assert
        result.Should().Be("Choose ");
    }

    [Fact]
    public void Spaces_left_by_a_placeholder_that_resolved_to_nothing_are_trimmed()
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add("First", "John");
        documentData.Add("Last", string.Empty);

        //Act
        var result = "{First} {Last}".ParseValue(documentData, null);

        //Assert
        result.Should().Be("John");
    }

    [Fact]
    public void Spaces_left_by_missing_data_without_an_error_message_are_trimmed()
    {
        //Act
        var result = "ABC {DataX}".ParseValue(null, null, false);

        //Assert
        result.Should().Be("ABC");
    }

    [Fact]
    public void Trailing_spaces_in_a_data_value_are_trimmed()
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add("Word", "Choose  ");

        //Act
        var result = "{Word}".ParseValue(documentData, null);

        //Assert
        result.Should().Be("Choose");
    }

    [Fact]
    public void A_table_cell_keeps_the_spaces_written_in_its_format()
    {
        //Arrange
        var row = new Dictionary<string, string> { { "A", "x" }, { "B", string.Empty } };

        //Act
        var written = "{A} ".ParseValue(row);
        var resolved = "{A} {B}".ParseValue(row);

        //Assert
        written.Should().Be("x ");
        resolved.Should().Be("x");
    }
}
