/*
 
 EVENT  
        Hadise demekdir. Ozunde bir veya birnece function saxlayir. 
        Ve event (hadise ) bas verdikde 

        aftomatiq o function-lar invoke edilir 
 
 
 event => =  operatoru ile ishleye bilmirler
 
 
 */

using Event;

bool Foo(int num)
{
    Console.WriteLine("Hakuna Matita");
    return num % 2 == 0;
}



NumberControl control = new(Foo);

control.Num = 2;
