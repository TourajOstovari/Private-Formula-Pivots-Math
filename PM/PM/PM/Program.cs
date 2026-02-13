// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World! This private way to find pivots of asset.");
Console.WriteLine("Enter Price:");
double PR = double.Parse(Console.ReadLine());
var MT = System.Math.Sqrt(PR);
Console.WriteLine(MT);
double[] TOPS = new double[5];
double[] LOWS = new double[5];
Console.WriteLine("Enter Steps:");
double st = 0.0f;
st = double.Parse(Console.ReadLine());
TOPS[0] = Math.Pow((MT + st), 2);
TOPS[1] = Math.Pow((Math.Sqrt(TOPS[0]) + st), 2);
TOPS[2] = Math.Pow((Math.Sqrt(TOPS[1]) + st), 2);
TOPS[3] = Math.Pow((Math.Sqrt(TOPS[2]) + st), 2);
TOPS[4] = Math.Pow((Math.Sqrt(TOPS[3]) + st), 2);
///
/// 
/// 
/////////////////////////////////////
LOWS[0] = Math.Pow((MT - st), 2);
LOWS[1] = Math.Pow((Math.Sqrt(LOWS[0]) - st), 2);
LOWS[2] = Math.Pow((Math.Sqrt(LOWS[1]) - st), 2);
LOWS[3] = Math.Pow((Math.Sqrt(LOWS[2]) - st), 2);
LOWS[4] = Math.Pow((Math.Sqrt(LOWS[3]) - st), 2);

Console.WriteLine("TOPS PIVOTS:");
foreach (int i in TOPS)
{
    Console.WriteLine(i);
}
Console.WriteLine("LOWS PIVOTS:");
foreach (int i in LOWS)
{
    Console.WriteLine(i);
}