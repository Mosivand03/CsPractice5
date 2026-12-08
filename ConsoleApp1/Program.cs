// Mohammad Mosivand
// Tamrin 1
// Dar in tamrin shomareh mah az sal darift mishavad
// Nam fasl an mah namaiesh dadeh mishavad
using System.Formats.Asn1;

Console.Clear();
System.Console.Write("Number: ");
var number=Convert.ToInt32(Console.ReadLine());
if (number<=0)
    System.Console.WriteLine("Error");
else if (number<=3)
    System.Console.WriteLine("Spring");
else if (number<=6)
    System.Console.WriteLine("Summer");
else if (number<=9)
    System.Console.WriteLine("Fall");
else if (number<=12)
    System.Console.WriteLine("Winter");
else
    System.Console.WriteLine("Error");