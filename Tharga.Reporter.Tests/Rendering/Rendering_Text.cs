using AwesomeAssertions;
using Moq;
using PdfSharp.Drawing;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Tharga.Reporter.Entity.Util;
using Tharga.Reporter.Interface;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

public class Rendering_Text
{
    [Fact]
    public void When_rendering_text()
    {
        //Arrange
        Tharga.Reporter.Fonts.ReporterFontResolver.EnsureInstalled();
        var text = new Text { Value = "Hello" };
        var graphicsMock = new Mock<IGraphics>(MockBehavior.Strict);
        graphicsMock.Setup(x => x.MeasureString(It.IsAny<string>(), It.IsAny<XFont>(), It.IsAny<XStringFormat>())).Returns(new XSize { Height = 1000, Width = 1000 });
        graphicsMock.Setup(x => x.MeasureString(It.IsAny<string>(), It.IsAny<XFont>())).Returns(new XSize { Height = 1000, Width = 1000 });
        graphicsMock.Setup(x => x.DrawString(It.IsAny<string>(), It.IsAny<XFont>(), It.IsAny<XBrush>(), It.IsAny<XRect>(), It.IsAny<XStringFormat>()));
        var renderData = new RenderData(graphicsMock.Object, new XRect(), new Section(), null, new PageNumberInfo(1, 2), null, false, new RenderContext());

        //Act
        text.Render(renderData);

        //Assert
        graphicsMock.Verify(x => x.DrawString("Hello", It.IsAny<XFont>(), It.IsAny<XBrush>(), It.IsAny<XRect>(), It.IsAny<XStringFormat>()), Times.Once);
        renderData.ElementBounds.Size.Should().Be(new XSize(1000, 1000));
    }

    [Fact]
    public void Trailing_spaces_in_the_value_reach_the_page()
    {
        //Arrange
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Choose " });
        section.Pane.ElementList.Add(new Text { Value = "wisely", Left = "2cm" });
        var graphics = new RecordingGraphicsFactory();

        //Act
        new Renderer(graphics, new Template(section)).GetPdfBinary(PdfSharp.PageSize.A4);

        //Assert
        graphics.Strings.Select(x => x.Text).Should().Contain(["Choose ", "wisely"]);
    }
}
