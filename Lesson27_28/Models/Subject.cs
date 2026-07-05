using System.Xml.Serialization;

namespace Lesson27_28.Models;

[Serializable] // Fenn
public struct Subject
{
    [XmlAttribute] // [XmlIgnore]
    public string Name { get; set; }

    [XmlAttribute]
    public int Degree { get; set; }

    [XmlAttribute]
    public int Lessons { get; set; }
}
