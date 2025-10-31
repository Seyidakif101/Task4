using ConsoleApp3;
    Console.Write("0-dan 5-e eded daxil et: ");
    int num = Convert.ToInt32(Console.ReadLine());
if(num>=0||num<=5)
{
    var color = (ColorTyp)num;
    Console.WriteLine($"Reng qarsiligi: {color.ToString()}");
}
else
{
    Console.WriteLine("Invalid color code");
}
