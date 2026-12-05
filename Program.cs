

Console.Clear();
Console.Write("Year=12 month");
Console.WriteLine("number: ");
int number=Convert.ToInt32(Console.ReadLine());
if (1<=number && number<=3)
Console.WriteLine("spring");
else if (4<=number && number<=6)
Console.WriteLine("summer");
else if (7<=number && number<=9)
Console.WriteLine("autumn");
else if (10<=number && number<=12)
Console.WriteLine("winter");
else 
Console.WriteLine("Error");