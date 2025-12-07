/*
    1. readonly                 +
    2. Static Constructor       +
    3. Operator overloading     +
    4. indexer                  +



    ELAVE: SMTP, JsonSerialize,  HTTPCLIENT (API)
 */


//using ReadOnly;
//using System.Text.Json;


////// @ => deishen adlandirilan zaman onun onunde qoyula biler
////ReadonlyAndConst readonlyAndConst= new ReadonlyAndConst(55);

////Console.WriteLine(readonlyAndConst.QanQrupu);



//// ---------------------------------------------------------------------------------------------

////StaticConstructor @static = new StaticConstructor();
////StaticConstructor @static_1 = new StaticConstructor("Vusal", "Huseynzade", 19);
////StaticConstructor @static_2 = new StaticConstructor();



////Console.WriteLine(StaticConstructor.Date_);



//// OPERATOR OVERLOADING

//Fraction num_1 = new Fraction(1, 2);
////Fraction num_2 = new Fraction(3, 5);

////Fraction num_3 = num_1 + num_2;


////Console.WriteLine(num_3);

////Console.WriteLine(num_1 == num_2);


////Fraction num_4 = -num_3;



//Console.WriteLine(num_1[3]);
// -----------------------------------------------------------------------------
//  ELAVE: SMTP, JsonSerialize, HTTPCLIENT (API)


using ReadOnly;
using System.Text.Json;

//string data = File.ReadAllText("..\\..\\..\\users.json");
//Console.WriteLine(data);

//List<Person>? people = JsonSerializer.Deserialize<List<Person>>(data);

//foreach (var item in people)
//{
//    Console.WriteLine(item.username);
//}



var data = new HttpClient();
var response = data.GetStringAsync("https://jsonplaceholder.typicode.com/users").Result;

Console.WriteLine(response);

