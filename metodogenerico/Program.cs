
using metodogenerico;

var echo1 = UtileriaGenerica.Echo(35);
var echo2 = UtileriaGenerica.Echo("progrmacion III");

Console.WriteLine($"Echo int: {echo1}");
Console.WriteLine($"Echo string: {echo2}");



Console.WriteLine($"5 es igual que 5:{UtileriaGenerica.Esigual (5,5)}");
Console.WriteLine($"a es igual que b:{UtileriaGenerica.Esigual("a", "b")}");
Console.WriteLine($"Max entre 7 y 5: {UtileriaGenerica.Max(7, 5)}");

var repetirenteros = UtileriaGenerica.repetir(10, 10);
Console.WriteLine($"repeticion de enteros: {string.Join (",",repetirenteros)}");


Console.WriteLine("000000000000000000000000000000000000000");



void  mostrarinformacion<T>(T  valor ) {

    Console.WriteLine($"Valor recibido: (valor)");

    mostrarinformacion<int>(50);
    mostrarinformacion<string>("hola mundo");


int x = 3;

    string resultado = x > 0 ? "positivo" : "negativo";

    if (x > 0)
        resultado = "positivo";
    else
        resultado = "negativo";

    Console.ReadLine();
}