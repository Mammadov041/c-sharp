
// Exception and Exception Handling
/*
    1. try       => Daxilinde yazilmish kod yoxlanilir error olarsa tutulub compiler CATCH -a gonderilir
    2. catch     => Error olduqda catch ishleyir
    3. finally   => Error olsada olmasada ishleyen block
    4. throw     => Ozkodumuzda bilerekden error atmaq ucundur
    5. re-throe, inner Exception
    6. when      => catch-e  shert vermek ucundur

*/

//Console.Write("Deyer daxil edin: ");
//int num = Convert.ToInt32(Console.ReadLine());

//try
//{
//    Console.WriteLine(10 / num);
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine(ex);
//    Console.WriteLine();
//    Console.WriteLine(ex.StackTrace);
//    Console.WriteLine();
//    Console.WriteLine(ex.Message);
//    Console.WriteLine();
//    Console.WriteLine(ex.Source);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch // empty
//{

//}






//try
//{
//    Console.WriteLine(10 / num);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//finally
//{
//    Console.WriteLine("FINALLY");
//}

// ------------------------------------------------------
// throw

//int CalculateAge(int BRT)
//{
//    if(BRT < 0 || BRT > 2999)
//    {
//        throw new ArgumentOutOfRangeException("Daxil edilmish Dogum ili Dogru deyil");
//    }

//    return DateTime.Now.Year - BRT;
//}



//Console.Write("Dogum Ili daxil edin:  ");
//int BirthDate = Convert.ToInt32(Console.ReadLine());

//try
//{
//    Console.WriteLine("Sizin Yashiniz: " + CalculateAge(BirthDate));
//}
//catch(Exception ex)
//{
//    Console.WriteLine(ex);
//}

//Console.WriteLine("END");


// ----------------------------------------------------------------------------------
// re trow
//int CalculateAge(string BRT)
//{
//    int BRT_ = 0;
//    try
//    {
//        BRT_ = Convert.ToInt32(BRT);
//    }
//    catch 
//    {
//        // re - throw
//        throw new Exception("String Int-e type cast edile bilmez");
//    }



//    if (BRT_ < 0 || BRT_ > 2999)
//    {
//        throw new ArgumentOutOfRangeException("Daxil edilmish Dogum ili Dogru deyil");
//    }

//    return DateTime.Now.Year - BRT_;
//}



//Console.Write("Dogum Ili daxil edin:  ");
//var BirthDate = Console.ReadLine();

//try
//{
//    Console.WriteLine("Sizin Yashiniz: " + CalculateAge(BirthDate));
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.ToString());
//}

//Console.WriteLine("END");

// ----------------------------------------------------------------------------------------------------------
//// inner exteption

//Console.Write("Dogum Ili daxil edin:  ");
//string BirthDate = Console.ReadLine(); ;

//try
//{
//    int BRT = int.Parse(BirthDate);

//    Console.WriteLine(DateTime.Now.Year - BRT);
//}
//catch(Exception ex)
//{
//    try
//    {
//        int BRT;
//        int.TryParse(BirthDate, out BRT);

//        int age = DateTime.Now.Year - BRT;
//        Console.WriteLine(age);
//    }
//    catch 
//    {
//        Console.WriteLine("Alinmir yashi yoxlamaq");

//    }
//}

// -------------------------------------------------------------------------------------------

string GetName(string[] names, int index)
{
    try
    {
        return names[index];
    }
    catch (IndexOutOfRangeException ex) when (index > names.Length)
    {
        return "Daxil edilmish Index limitden boyukdur";
    }
    catch (IndexOutOfRangeException ex) when (index < 0)
    {
        return "Daxil edilmish Index Menfi ola bilmez";
    }
}



string[] names = new string[5] { "Hesen", "Huseyn", "Eli", "Qasan", "Quseyn"};

Console.WriteLine(GetName(names, 30));






