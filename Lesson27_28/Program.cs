using Lesson27_28.Models;
using Newtonsoft.Json;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace Lesson27_28;

/*
 ...............

Id => 1
Name => Kamran
Surname => Karimzada

...............

Serialization => melumati meuyyen standart-a salmaq
Deserilization => hemin standartdan melumati almaq nezerde tutulur

---------------------------

1. Json {  } ( Rest api => yeni texnologiyadir ) 
2. Xml ( Soap api => kohne texnologiya ) 
3. Binary 
4. Yaml ( test )
 
 
 */

public class Program
{
    public static void XmlWriter()
    {
        var cars = new List<Car>() {
            new Car() {Make = "Kia", Model = "K5", Year = 2017 },
            new Car() {Make = "Mercedes", Model = "C 300", Year = 2019},
            new Car() {Make = "BMW", Model = "528 i", Year = 2023 }
        };

        using (var writer = new XmlTextWriter("cars.xml", System.Text.Encoding.UTF8))
        {
            writer.Formatting = System.Xml.Formatting.Indented;

            writer.WriteStartDocument();

            writer.WriteStartElement("cars");


            foreach (var car in cars)
            {
                writer.WriteStartElement("car");

                // Element ile olan versiya
                //  writer.WriteElementString(nameof(car.Year), car.Year.ToString());
                //  writer.WriteElementString(nameof(car.Model), car.Model);
                //  writer.WriteElementString(nameof(car.Make), car.Make);

                // Atribute

                writer.WriteAttributeString(nameof(car.Year), car.Year.ToString());
                writer.WriteAttributeString(nameof(car.Model), car.Model);
                writer.WriteAttributeString(nameof(car.Make), car.Make);

                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.WriteEndDocument();
        }





    }

    public static void XmlReader()
    {
        XmlDocument xmlDocument = new XmlDocument();

        xmlDocument.Load("cars.xml");

        var root = xmlDocument.DocumentElement;

        if (root.HasChildNodes)
        {
            foreach (XmlNode node in root.ChildNodes)
            {
                var car = new Car()
                {
                    Year = int.Parse(node.Attributes[0].Value),
                    Model = node.Attributes[1].Value,
                    Make = node.Attributes[2].Value,
                };

                Console.WriteLine(car);


            }
        }

    }

    // Xml Serializer, Deserializer

    // Atribute-lari ac, Atribute kimi yazsin ( Xml olanlari )
    public static void XmlSerialize()
    {
        var army = new TranslatorArmy
        {
            Name = "Step IT Academy",
            Location = "Koroglu Rehimov",
            Translators = new List<Translator>
            {
                    new Translator("Kamran", "Karimzada", 1)
                    {
                            Subjects = new List<Subject>
                            {
                                    new Subject{ Name = "C#", Degree = 42, Lessons = 18},
                                    new Subject{ Name = "C++", Degree = 1, Lessons = 100},
                                    new Subject{ Name = "java", Degree = 15, Lessons = -15},
                            }
                    },
                    new Translator("Xayyam", "Qasimov", 2)
                    {
                            Subjects = new List<Subject>
                            {
                                    new Subject{ Name = "C", Degree = 35, Lessons = 17},
                                    new Subject{ Name = "ASP.Net Core", Degree = 14, Lessons = 48},
                                    new Subject{ Name = "HTML/CSS", Degree = 57, Lessons = 9},
                            }
                    },
                    new Translator("Vuqar", "Hasanli", 3)
                    {
                            Subjects = new List<Subject>
                            {
                                    new Subject{ Name = "Roboto Texnika", Degree = 60, Lessons = 120},
                                    new Subject{ Name = "Photoshop", Degree = 13, Lessons = 19}
                            }
                    }
            }
        };

        var xml = new XmlSerializer(typeof(TranslatorArmy));
        using var fs = new FileStream("TranslatorArmy.xml", FileMode.Create);
        xml.Serialize(fs, army);

        Console.WriteLine("Ready");
    }

    public static void XmlDeserialize()
    {
        TranslatorArmy army = null;

        var xml = new XmlSerializer(typeof(TranslatorArmy));
        using var fs = new FileStream("TranslatorArmy.xml", FileMode.Open);
        army = xml.Deserialize(fs) as TranslatorArmy;

        Console.WriteLine("Deserialized");
        Console.WriteLine(army);
    }

    /////////////////////////////////////////////////////////

    // Json Serializer, Deserializer

    public static void JSONSerializeMethod()
    {
        Car[] cars =
        {
                new Car{ Model = "Mustang", Make = "Ford", Year = 1964 },
                new Car{ Model = "La Ferrari", Make = "Ferrari", Year = 2000 },
                new Car{ Model = "Chiron", Make = "Buggati", Year = 2018 }
        };


        //// Way 1
        // {
        //     JsonSerializerOptions op = new JsonSerializerOptions();
        //     op.WriteIndented = true;
        //     //Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(cars, op));
        //
        //
        //     var jsonString = System.Text.Json.JsonSerializer.Serialize(cars, op);
        //     File.WriteAllText("cars.json", jsonString);
        // }


        // Way 2
        {
            var jsonString = JsonConvert.SerializeObject(cars, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText("carsWithNewtonsoft.json", jsonString);
        }
    }

    public static void JSONDeserializeMethod()
    {
        Car[] cars = null;

        //// Way 1
        {
           // using FileStream fs = new FileStream("cars.json", FileMode.Open);
           // cars = System.Text.Json.JsonSerializer.Deserialize<Car[]>(fs);
        }


        //// Way 2
        {
            var stringData = File.ReadAllText("carsWithNewtonsoft.json");
            cars = JsonConvert.DeserializeObject<Car[]>(stringData);
        }


        foreach (var car in cars)
            Console.WriteLine(car);
    }




    static void Main(string[] args)
    {
        #region XmlWriter and XmlReader

        // Console.WriteLine("XmlWriter started");
        // 
        // XmlWriter();
        // 
        // Console.WriteLine("XmlWriter successfully ended");

        // Console.WriteLine("XmlReader started");
        //
        // XmlReader();
        //
        // Console.WriteLine("XmlReader successfully ended");

        #endregion

        #region XmlSerialize and XmlDeserialize

        // Console.WriteLine("XmlSerialize started");
        // 
        // XmlSerialize();
        // 
        // Console.WriteLine("XmlSerialize successfully ended");

        // Console.WriteLine("XmlDeserialize started");
        // 
        // XmlDeserialize();
        // 
        // Console.WriteLine("XmlDeserialize successfully ended");

        #endregion


        #region Json Serializer, Deserializer

       // Console.WriteLine("JSONSerializeMethod started");
       //
       // JSONSerializeMethod();
       //
       // Console.WriteLine("JSONSerializeMethod successfully ended");

        Console.WriteLine("JSONDeserializeMethod started");

        JSONDeserializeMethod();

        Console.WriteLine("JSONDeserializeMethod successfully ended");


        #endregion

    }
}
