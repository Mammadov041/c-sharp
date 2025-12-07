/*
    *** Serialization ***
    
    - XML
    - Json

 */
//using Srialization___;
//using System.Text;
//using System.Text.Json.Nodes;
//using System.Xml;
//using System.Xml.Serialization;

//// xml Writer .. Serialization
//void XMLWriter(List<Car>? cars)
//{

//    using XmlTextWriter writer = new("../../../cars.xml", Encoding.Default);

//    writer.Formatting = Formatting.Indented;

//    writer.WriteStartDocument(); // file yazmaqa bashladiqimizi bildirir

//    writer.WriteStartElement("cars");

//    foreach (Car car in cars!)
//    {
//        writer.WriteStartElement("car");

//        //writer.WriteElementString(nameof(car.Year), car?.Year.ToString());
//        //writer.WriteElementString(nameof(car.Vendor), car?.Vendor?.ToString());
//        //writer.WriteElementString(nameof(car.Make), car?.Make?.ToString());

//        writer.WriteAttributeString(nameof(car.Year), car?.Year.ToString());
//        writer.WriteAttributeString(nameof(car.Vendor), car?.Vendor?.ToString());
//        writer.WriteAttributeString(nameof(car.Make), car?.Make?.ToString());

//        writer.WriteEndElement();
//    }
//    writer.WriteEndElement();

//    writer.WriteEndDocument(); // yazmaq sonlandirildi  
//}


//// xml reader  .. DeSerialization
//List<Car> XmlReader(string fileName)
//{
//    List<Car>? cars = new();

//    XmlDocument xmlDoc = new XmlDocument();
//    xmlDoc.Load(fileName);

//    XmlElement? root = xmlDoc.DocumentElement;

//    if (root != null)
//    {
//        if (root.HasChildNodes)
//        {
//            foreach (XmlNode item in root.ChildNodes)
//            {
//                Car car = new Car()
//                {
//                    Year = int.Parse(item.Attributes![0].Value),
//                    Vendor = item.Attributes![1].Value,
//                    Make = item.Attributes![2].Value
//                };
//                cars.Add(car);
//            }
//        }
//    }

//    return cars;
//}


//--------------------------



//List<Car> cars = new()
//{
//    new(){Year = 2015, Vendor="Toyota", Make="Prius" },
//    new(){Year = 2012, Vendor="Mercedes", Make="W210" },
//    new(){Year = 2013, Vendor="Tesla", Make="Model 3" },
//    new(){Year = 2020, Vendor="Toyota", Make="Prius C" },
//    new(){Year = 2015, Vendor="Hyundai", Make="Elantra" },
//};


//XMLWriter(cars);



//List<Car> cars = XmlReader("../../../cars.xml");
//foreach (var item in cars)
//    Console.WriteLine(item);


// ----------------------------------------------------------------
//// way 1
//Subject subject = new Subject() { Name="Riyaziyyat", Degree=5, Lessons=25};

//using FileStream fs = new("../../../cars_1.xml", FileMode.Create, FileAccess.Write);


//var xml = new XmlSerializer(typeof(Subject));
//xml.Serialize(fs, subject);



//// way 2
//List<Subject> list = new()
//{
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//};

//using FileStream fs = new("../../../cars_1.xml", FileMode.Create, FileAccess.Write);


//var xml = new XmlSerializer(typeof(List<Subject>));
//xml.Serialize(fs, list);


////// way 3
//List<Subject> list = new()
//{
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//    new(){ Name="Riyaziyyat", Degree=5, Lessons=25},
//};

//School school = new School()
//{
//    Name = "Step It Academy",
//    subjects = list,
//};


//using FileStream fs = new("../../../cars_1.xml", FileMode.Create, FileAccess.Write);


//var xml = new XmlSerializer(typeof(School));
//xml.Serialize(fs, school);



//// Deserialize
//List<Subject>? list = null;
//using FileStream fs = new("../../../cars_1.xml", FileMode.Open, FileAccess.Read);
//var xml = new XmlSerializer(typeof(List<Subject>));


//list = xml.Deserialize(fs) as List<Subject>;

//foreach (var item in list)
//    Console.WriteLine(item.Name);
// --------------------------------------------------------------------------------------------------------
// --------------------------------------------------------------------------------------------------------
// --------------------------------------------------------------------------------------------------------

// *** JsonArray Serialization ***

// []   => array  => list olduqunu
// {}   => object

using Srialization___;
using System.Text.Json;
using System.Xml;
using Newtonsoft.Json;
using Srialization___.Models;

List<Car> cars = new()
{
    new(){Year = 2015, Vendor="Toyota", Make="Prius" },
    new(){Year = 2012, Vendor="Mercedes", Make="W210" },
    new(){Year = 2013, Vendor="Tesla", Make="Model 3" },
    new(){Year = 2020, Vendor="Toyota", Make="Prius C" },
    new(){Year = 2015, Vendor="Hyundai", Make="Elantra" },
};


//// way 1  *** Serialize

//string jsonstr = JsonSerializer.Serialize(cars);
//Console.WriteLine(jsonstr);

//File.WriteAllText("../../../carsJson.json", jsonstr);



//// way 2   *** Serialize
//JsonSerializerOptions serializerOptions = new JsonSerializerOptions();
//serializerOptions.WriteIndented = true;


//string jsonstr = JsonSerializer.Serialize(cars, serializerOptions);
//Console.WriteLine(jsonstr);

//File.WriteAllText("../../../carsJson.json", jsonstr);


//// way 3 *** Serialize
//string jsonStr = Newtonsoft.Json.JsonConvert.SerializeObject(cars, Newtonsoft.Json.Formatting.Indented);
//File.WriteAllText("../../../carsnewTonsoftJson.json", jsonStr);




//// way 1 *** 
//string jsontxt = File.ReadAllText("../../../carsJson.json");

//var list = System.Text.Json.JsonSerializer.Deserialize<List<Car>>(jsontxt);

//foreach (var item in list)
//    Console.WriteLine(item);

////// way 2 *** 
//string jsontxt = File.ReadAllText("../../../carsJson.json");

//var list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Car>>(jsontxt);

//foreach (var item in list)
//    Console.WriteLine(item);



//

/*
 
{
    "id": 1,
    "name": "Leanne Graham",
    "username": "Bret",
    "email": "Sincere@april.biz",
    "address": {
        "street": "Kulas Light",
        "suite": "Apt. 556",
        "city": "Gwenborough",
        "zipcode": "92998-3874",
        "geo": {
            "lat": "-37.3159",
            "lng": "81.1496"
        }
    },
    "phone": "1-770-736-8031 x56442",
    "website": "hildegard.org",
    "company": {
        "name": "Romaguera-Crona",
        "catchPhrase": "Multi-layered client-server neural-net",
        "bs": "harness real-time e-markets"
    }
}
 
 */

string txt = File.ReadAllText("../../../carsJson.json");

Console.WriteLine(txt);

List<User>? users = System.Text.Json.JsonSerializer.Deserialize<List<User>>(txt);

foreach (var user in users)
{
    Console.WriteLine(user.Id);
    Console.WriteLine(user.email);
    Console.WriteLine(user.address.zipcode);
    Console.WriteLine(user.company.name);
    Console.WriteLine();
}