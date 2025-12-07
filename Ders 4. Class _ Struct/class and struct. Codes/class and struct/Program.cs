using classAndStruct;
using myLiblary;




// Struct and class
// Struct => Value type-dir. Stack-de saxlanilir. Inheritance-de ishtirak etmir
// Oz kicik hecimli type-larimizda istifade edirik


// Default olaraq access modifiers  Private-dir
// Biz Struct-da Parametrli constructor yaradmish olsaq bele default olan silinmir



//void changeStruct(ref PointStruct other)
//{
//    other.x = 123;
//}


//PointStruct point; // stack
////PointStruct point2 = new PointStruct(15,11); // stack

//point.x = 15;
//point.y = 25;

//changeStruct(ref point);
//Console.WriteLine(point.x);


////PointStruct pointStruct = point;
////pointStruct.x = 1;
////Console.WriteLine(point.x);

//// ---------------------------------------------------------------------------------------------
//// Access Modifiers

//PointClass point = new PointClass();


// -------------------------------------------------------------------------------------------------
// Class => Reference type-dir. Heap-de saxlanilir. new keywordu ile yaranmalidir
// default olaraq private-dir

//PointClass point = new PointClass(21, 41);


////PointClass point_2 = new PointClass() { x = 11, y = 21 }; // initalizer
//PointClass pointClass = point;
//point.y = 100;
//Console.WriteLine(pointClass.y);


//Person person = new Person("Vusal");
//person.SetName("Amil");
//person.Surname = "Hesenzade";


//person.Age = 30000;



//Console.WriteLine(person.Surname) ;
//Console.WriteLine(person.FullName);



// ------------------------------------
// 

object student = new Student("Huseyn", "Huseynzade", 15);

Console.WriteLine(student);



