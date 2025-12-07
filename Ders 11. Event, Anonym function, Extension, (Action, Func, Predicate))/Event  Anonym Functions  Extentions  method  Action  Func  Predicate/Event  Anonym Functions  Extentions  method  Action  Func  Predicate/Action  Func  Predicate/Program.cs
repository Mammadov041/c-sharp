/*
    1. Action  Func  Predicate  (Hazir Delegate)            +
    2. Anonym Functions                                     +
    3. Event                                                +
    4. Extentions  method                                   +                      
 */


#region Hazir Delegate

// Hazir Delegate


using Action__Func__Predicate;

// Some.MyVoidDelegate a = Some.Step;

// Action       => Void return typeli function pointer. (prametrli ve parametrsiz ola bilir) (Generic ve non generic olur)
// Func         => Void-den basqa butun type-larda return ola bilir. (Ancaq generic olur)
// Predicate    => bool return eden bir parametrli pointer



//// Action  ->  Return type => Void

//Action ptr = Some.Step;
//Action<int> ptr_1 = Some.Step_1;
//Action<int, double, string> ptr_2 = Some.Step_2;





//// Func    -> Return type -> void-den basqa hershey

//Func<int> func = Some.Calculate;
//Func<int, string, double> func1 = Some.Calculate_1;




////// Predicate    ->  
////Predicate<int> predicate = Some.Compare;


//Some.CallFunction(Some.Foo);
//Some.CallFunction(Some.Foo);
//Some.CallFunction(Some.Foo);
//Some.CallFunction(Some.Doo);
//Some.CallFunction(Some.Doo);
//Some.CallFunction(Some.Doo);
//Some.CallFunction(Some.Too);

#endregion Hazir Delegate
