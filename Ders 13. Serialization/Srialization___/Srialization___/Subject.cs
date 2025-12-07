using System.Xml.Serialization;

namespace Srialization___;


[Serializable]  // => attribut (Class-in serialize  edile bileceyini bildirir)
public class Subject
{
    [XmlAttribute] //  [XmlAttribute("cavid")]  => istesek add vere bilirik
    public string? Name{ get; set; }

    [XmlElement]
    public int Degree{ get; set; }

    // [XmlIgnore]  => serializae etmek istemirikse ignor edirik
    public int Lessons{ get; set; }
}
