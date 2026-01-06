using System;
using System.Xml;

class Program
{
    static void Main()
    {
        XmlWriter writer = XmlWriter.Create("MyCollection.xml");

        writer.WriteStartDocument();
        writer.WriteStartElement("Collection");

        writer.WriteStartElement("Item");
        writer.WriteElementString("Title", "The Hobbit");
        writer.WriteElementString("Author", "J.R.R. Tolkien");
        writer.WriteElementString("Year", "1937");
        writer.WriteElementString("AdditionalInfo", "First edition, hardcover");
        writer.WriteEndElement();

        writer.WriteStartElement("Item");
        writer.WriteElementString("Title", "Abbey Road");
        writer.WriteElementString("Author", "The Beatles");
        writer.WriteElementString("Year", "1969");
        writer.WriteElementString("AdditionalInfo", "Vinyl, special edition");
        writer.WriteEndElement();

        writer.WriteEndElement();
        writer.WriteEndDocument();
        writer.Close();

        Console.WriteLine("XML document saved as MyCollection.xml");
        Console.ReadLine();
    }
}
