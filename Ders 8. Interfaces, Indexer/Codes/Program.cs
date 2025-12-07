//// Indexer
//using Interface_Indexer;
//int a = 10;
//Some some = new Some();
//some.Name = "Kamal";
//some.Surname = "Kamalli";

//Console.WriteLine(some[2]);
//some[12] = 100;

//Console.WriteLine(some[2]);
//  ------------------------------------
//  ------------------------------------

//// Interface

//using Interface_Indexer;

//Printer p = new Printer();
//Scaner s = new Scaner();

//IElectronic e = p;

//IElectronic[] arr = { p, s };


//p.Doo();
//e.Doo();

// ---------------------------------------

//using Interface_Indexer;

//SooMe sooMe = new SooMe();

//IA a = sooMe;
//IB b = sooMe;


// -------------------------------------------

using Interface_Indexer.Models;

Some some = new Some();

some.Foo();
//some.Bar(); // error

IA a = some;
a.Bar();
