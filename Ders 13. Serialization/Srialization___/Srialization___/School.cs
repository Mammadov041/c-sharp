using System.Xml.Serialization;

namespace Srialization___;

[Serializable]
public  class School
{
    [XmlAttribute]
    public string? Name { get; set; }

    [XmlArray]
    public List<Subject>? subjects { get; set; }
}
