using AwesomeAssertions;
using PdfSharp;
using Tharga.Reporter.Entity;
using Tharga.Reporter.Entity.Element;
using Xunit;

namespace Tharga.Reporter.Tests.Rendering;

public class Rendering_a_hide_value_without_document_data
{
    [Fact]
    public void A_text_box_with_a_hide_value_is_hidden()
    {
        //Arrange
        var section = new Section();
        section.Pane.ElementList.Add(new TextBox { Value = "Hidden", HideValue = "Flag", Width = "5cm", Height = "2cm" });
        section.Pane.ElementList.Add(new Text { Value = "Shown", Top = "3cm" });
        var graphics = new RecordingGraphicsFactory();

        //Act
        var act = () => new Renderer(graphics, new Template(section)).GetPdfBinary(PageSize.A4);

        //Assert
        act.Should().NotThrow();
        graphics.Strings.Select(x => x.Text).Should().Contain("Shown").And.NotContain("Hidden");
    }

    [Fact]
    public void A_text_with_a_hide_value_is_hidden()
    {
        //Arrange
        var section = new Section();
        section.Pane.ElementList.Add(new Text { Value = "Hidden", HideValue = "Flag" });
        section.Pane.ElementList.Add(new Text { Value = "Shown", Top = "3cm" });
        var graphics = new RecordingGraphicsFactory();

        //Act
        var act = () => new Renderer(graphics, new Template(section)).GetPdfBinary(PageSize.A4);

        //Assert
        act.Should().NotThrow();
        graphics.Strings.Select(x => x.Text).Should().Contain("Shown").And.NotContain("Hidden");
    }
}
