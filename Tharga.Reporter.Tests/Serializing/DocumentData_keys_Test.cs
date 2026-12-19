using System.Xml;
using AwesomeAssertions;
using Tharga.Reporter.Entity;
using Xunit;

namespace Tharga.Reporter.Tests.Serializing;

public class DocumentData_keys_Test
{
    [Theory]
    [InlineData("Customer name")]
    [InlineData("1st")]
    [InlineData("a/b")]
    [InlineData("R&D")]
    [InlineData("prefix:name")]
    [InlineData("")]
    public void A_key_that_is_not_an_xml_name_round_trips(string key)
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add(key, "Value");

        //Act
        var other = DocumentData.Load(documentData.ToXml());

        //Assert
        other.Get(key).Should().Be("Value");
    }

    [Fact]
    public void A_column_key_that_is_not_an_xml_name_round_trips()
    {
        //Arrange
        var documentData = new DocumentData();
        var table = new DocumentDataTable("Lines");
        table.AddRow(new Dictionary<string, string> { { "Unit price", "10" }, { "Qty", "2" } });
        documentData.Add(table);

        //Act
        var other = DocumentData.Load(documentData.ToXml());

        //Assert
        var row = other.GetDataTable("Lines").Rows.Cast<DocumentDataTableData>().Single();
        row.Columns.Should().Equal(new Dictionary<string, string> { { "Unit price", "10" }, { "Qty", "2" } });
    }

    [Fact]
    public void A_key_that_is_an_xml_name_is_still_written_as_the_element_name()
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add("A", "DataA");

        //Act
        var xml = documentData.ToXml();

        //Assert
        xml.OuterXml.Should().Be("<DocumentData><Data><A>DataA</A></Data></DocumentData>");
    }

    [Fact]
    public void An_item_element_without_a_key_attribute_is_read_as_a_key_named_item()
    {
        //Arrange
        var xml = new XmlDocument();
        xml.LoadXml("<DocumentData><Data><Item>Value</Item></Data></DocumentData>");

        //Act
        var documentData = DocumentData.Load(xml);

        //Assert
        documentData.Get("Item").Should().Be("Value");
    }

    [Fact]
    public void Comments_are_not_read_as_data()
    {
        //Arrange
        var xml = new XmlDocument();
        xml.LoadXml("<DocumentData><Data><!-- note --><A>DataA</A></Data><Table Name=\"T\"><!-- note --><Row><!-- note --><Col>V</Col></Row></Table></DocumentData>");

        //Act
        var documentData = DocumentData.Load(xml);

        //Assert
        documentData.Get("#comment").Should().BeNull();
        documentData.Get("A").Should().Be("DataA");
        var row = documentData.GetDataTable("T").Rows.Cast<DocumentDataTableData>().Single();
        row.Columns.Should().Equal(new Dictionary<string, string> { { "Col", "V" } });
    }

    [Fact]
    public void A_data_key_named_table_is_not_read_as_a_table()
    {
        //Arrange
        var documentData = new DocumentData();
        documentData.Add("Table", "Value");

        //Act
        var other = DocumentData.Load(documentData.ToXml());

        //Assert
        other.Get("Table").Should().Be("Value");
        other.GetDataTable(string.Empty).Should().BeNull();
    }
}
