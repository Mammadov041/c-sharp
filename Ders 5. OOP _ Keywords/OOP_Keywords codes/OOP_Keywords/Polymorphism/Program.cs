

// Polymorphism => Funksiyanin veya Objectin ozunu ishlenme yerine gore ferqli aparmasi
// Inheritence ve Virtual method olmalidir.
// overried => Ozumuz mutleq Keyword olaraq overried yazmaliyiq eks halda Musteqil funksiya sayilir



using Polymorphism.Models;

Car car = new ("Elantra","Hyundai", new DateTime(2015, 10, 10));
Car car_1 = new Tesla("Cyber Truck","Tesla", new DateTime(2023, 08, 29), 240.3);
var car_2 = new Tesla("Model 3","Tesla", new DateTime(2019, 10, 3), 90.25);



car.Print();
Console.WriteLine();
car_1.Print();
Console.WriteLine();
Console.WriteLine(car);


