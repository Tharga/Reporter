using AwesomeAssertions;
using Tharga.Reporter.Extensions;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

public class When_parsing_a_string_that_ends_with_whitespace
{
    [Fact]
    public void Basic()
    {
        //Arrange
        var input = "A ";

        //Act
        var result = input.ParseValue(null, null);

        //Assert
        result.Should().Be(input);
        result.Last().Should().Be(' ');
    }
}
