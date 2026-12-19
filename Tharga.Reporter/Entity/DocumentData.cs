using System.Xml;
using Tharga.Reporter.Interface;

namespace Tharga.Reporter.Entity;

public class DocumentData : IDocumentData
{
    private const string KeyedElementName = "Item";
    private const string KeyAttributeName = "Key";

    private readonly Dictionary<string, string> _data = new();
    private readonly List<DocumentDataTable> _dataTable = new();

    public string Get(string key)
    {
        return !_data.ContainsKey(key) ? null : _data[key];
    }

    public DocumentDataTable GetDataTable(string tableName)
    {
        var table = _dataTable.Find(itm => string.Compare(itm.TableName, tableName, StringComparison.InvariantCultureIgnoreCase) == 0);
        return table;
    }

    public void Add(string key, string value)
    {
        _data.Add(key, value);
    }

    public void Add(DocumentDataTable table)
    {
        var tbl = GetDataTable(table.TableName);
        if (tbl != null)
        {
            throw new InvalidOperationException(string.Format("There is already a table named {0} in the document data.", tbl.TableName));
        }

        _dataTable.Add(table);
    }

    public XmlDocument ToXml()
    {
        var xmd = new XmlDocument();
        var xmeList = xmd.CreateElement("DocumentData");
        xmd.AppendChild(xmeList);

        var xmeItemList = xmd.CreateElement("Data");
        xmeList.AppendChild(xmeItemList);
        foreach (var item in _data)
        {
            xmeItemList.AppendChild(CreateKeyedElement(xmd, item.Key, item.Value));
        }

        foreach (var table in _dataTable)
        {
            var xmeTable = xmd.CreateElement("Table");
            xmeTable.SetAttribute("Name", table.TableName);
            xmeList.AppendChild(xmeTable);
            foreach (var row in table.Rows)
            {
                if (row is DocumentDataTableData)
                {
                    var xmeRow = xmd.CreateElement("Row");
                    xmeTable.AppendChild(xmeRow);

                    var rowData = row as DocumentDataTableData;
                    foreach (var col in rowData.Columns)
                    {
                        xmeRow.AppendChild(CreateKeyedElement(xmd, col.Key, col.Value));
                    }
                }
                else if (row is DocumentDataTableGroup)
                {
                    var xmeGroup = xmd.CreateElement("Group");
                    xmeTable.AppendChild(xmeGroup);

                    var rowData = row as DocumentDataTableGroup;
                    xmeGroup.InnerText = rowData.Content;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(string.Format("Unknown document data table type {0}.", row.GetType()));
                }
            }
        }

        return xmd;
    }

    public static DocumentData Load(XmlDocument xmd)
    {
        var documentData = new DocumentData();

        var root = FindRoot(xmd);
        if (root == null)
        {
            return documentData;
        }

        foreach (var data in ChildElements(root, "Data"))
        {
            foreach (var node in ChildElements(data))
            {
                documentData.Add(GetKey(node), node.InnerText);
            }
        }

        foreach (var table in ChildElements(root, "Table"))
        {
            var tableName = table.GetAttribute("Name");
            var t = new DocumentDataTable(tableName);
            documentData.Add(t);
            foreach (var row in ChildElements(table))
            {
                switch (row.Name)
                {
                    case "Row":
                        var rw = new Dictionary<string, string>();
                        t.Rows.Add(new DocumentDataTableData(rw));
                        foreach (var col in ChildElements(row))
                        {
                            rw.Add(GetKey(col), col.InnerText);
                        }

                        break;
                    case "Group":
                        t.Rows.Add(new DocumentDataTableGroup(row.InnerText));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(string.Format("Unknown row type {0}.", row.Name));
                }
            }
        }

        return documentData;
    }

    private static XmlElement CreateKeyedElement(XmlDocument xmd, string key, string value)
    {
        XmlElement xme;
        if (IsElementName(key))
        {
            xme = xmd.CreateElement(key);
        }
        else
        {
            xme = xmd.CreateElement(KeyedElementName);
            xme.SetAttribute(KeyAttributeName, key);
        }

        xme.InnerText = value;
        return xme;
    }

    private static bool IsElementName(string key)
    {
        if (string.IsNullOrEmpty(key) || key == KeyedElementName)
        {
            return false;
        }

        try
        {
            XmlConvert.VerifyNCName(key);
            return true;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    private static string GetKey(XmlElement xme)
    {
        return xme.Name == KeyedElementName && xme.HasAttribute(KeyAttributeName) ? xme.GetAttribute(KeyAttributeName) : xme.Name;
    }

    private static XmlElement FindRoot(XmlDocument xmd)
    {
        if (xmd.DocumentElement?.Name == "DocumentData")
        {
            return xmd.DocumentElement;
        }

        return xmd.GetElementsByTagName("DocumentData").OfType<XmlElement>().FirstOrDefault() ?? xmd.DocumentElement;
    }

    private static IEnumerable<XmlElement> ChildElements(XmlElement parent, string name = null)
    {
        return parent.ChildNodes.OfType<XmlElement>().Where(x => name == null || x.Name == name);
    }
}