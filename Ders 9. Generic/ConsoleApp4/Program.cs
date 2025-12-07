// See https://aka.ms/new-console-template for more information
using ConsoleApp4.Models;
using System.Collections;
using System.ComponentModel;

Console.WriteLine("Hello, World!");

//Lesson.Nihad<double>();

Lesson.Nihad(10, 10.3);
Lesson.Nihad<float>(10.5f, 22.36f);
Lesson.Nihad<string>("Salam", "Sagol");



//Lesson.FindName<string, B>("Salam");


//LessonCLass<int> a = new();
//var b = new LessonCLass<int>();

//LessonCLass<int> c = new LessonCLass<int>();


// Collection => 
    // 1. Generic collection
List<int> a = new List<int> { 1, 2, 3 };
List<double> b = new List<double> { 1, 2, 3 };
List<string> c = new List<string> {  };

// 2. non-Generic collection

ArrayList list = new ArrayList();

list.Add(1);
list.Add(1.3);
list.Add("qwdqwdq");

Console.WriteLine(list[0]);

// Boxing    =>   valu type-in reference type cevrilmesi
// UnBoxing  =>   reference type  => value type cevrilmesi
