// Tamrin 2
// Dar in tamrin shomareh mah az sal dariaft mishavavd
// Va tedad rooz haie an mah namaiesh dadeh mishavad
Console.Clear();
System.Console.Write("Number: ");
var number=Convert.ToInt32(Console.ReadLine());
if (number<=0)
    System.Console.WriteLine("Error");
else if (number<=6)
    System.Console.WriteLine("31 rooz");
else if (number<=11)
    System.Console.WriteLine("30 rooz");
else if (number==12)
    System.Console.WriteLine("29 rooz");
else
    System.Console.WriteLine("Error");