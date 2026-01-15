
Console.Write("Введите n: ");
int n = int.Parse(Console.ReadLine());

/*int[] v = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
string r;
string e;*/
/*double[] a = new double[n + 1];
a[0] = 1;
int o;
o = 1;

double q = 0;*/
//int[] t = new int[10];

//List<int> divisors = bj(n);
//bool g;
//foreach (int d in divisors)
//  if (d != n) p += d;

//bool g = (p == n);

/*int t;
int u = 0;

/*while (t <= 100 && t * t <= n)
{
    t++;
    //p *= t;
}*/

//int[] t = new int[10];

/*do
{
    Console.Write("Введите число: ");
    string n = Console.ReadLine();

    //int[] t = new int[10];
    //int u = 0;

    if (!int.TryParse(n, out t))
    {
        Console.WriteLine($"NE VERNO!");
        continue;
        //g = false;
        //if (p % 10 == 0) Console.WriteLine();

    }

    Console.WriteLine($"{t}");
    u++;

    /*t[u] = j;
    u++;

    if (j == 0)
    {
        break;
    }

    for (int i = 0; i < u; i++)
    {
        if ((i + 1) % 5 == 0) Console.WriteLine();
    }

    if (u < 10 && t[u - 1] != 0)
    {
        Console.WriteLine("VSIO");
    }*/
//} while (t != 0);


//Console.WriteLine($"{t}");
//long dk = 0;
//long e1 = 1; long e2 = 1;
//dk += 1;
//List<int> numbers = new List<int>();
//int b1 = 0;
//dk += p;
//b1++;
/*int d1 = 1000;
double d2 = (dk - n1) / d1;
double l = 0;
/*double v = o % 10;
double x = Math.Round(v, 0);
double z;
z = r % 2;
double j = (s - 1) % 3;
/*double q = p + 1;
double u;
u = Math.Round(q, 0);
/*double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/
//Console.WriteLine($"a = {(nk / dk)}");

//for (int i = 1; i <= n; i++)
/*{
    //int w = 0;
    //while (u > 0)
    for (int r = 3; r <= n; r++)
    {
        long a = e1 + e2;
        dk += a;
        e1 = e2;
        e2 = a;
        //int e = (r);
        //bool c = (e == 2 || e == 4 || e == 8);
        //int a = r % 10;
        //int x = d * d + a * a;
        //Console.Write(i);
        //if (r % 7 == 0)
        //{
        //int s = SumOfDigits(r);*/
/*if (!IsPrime)
{
    List<int> divisors = GetDivisors(n);
    List<int> properDivisors = new List<int>();
    foreach (int d in divisors)
        if (d != 1 && d != n) properDivisors.Add(d);
    PrintList(properDivisors, 10);
}*/
//}
//p = p * 10 + e;
//u /= 10;
//double y = 0.4 * Math.Pow(x + 2, 2) + 1;
//l += (2 - y) * d2;
//Console.WriteLine($"133: {r / 133} {r % 133};\n134: {r / 134} {r % 134}");
//n1 = n2;
//n2 = ht;
//d1 = d2;
//d2 = fh;
//}
//int a = 1.0;
//double o2 = l - o;
//p += 1;
//Console.WriteLine($"{dk}");
//}
/*while (o <= 13.5)
{
    Console.Write($"{o:F1}");
    o += 0.5;
    if (((o - 1.0) / 0.5) % 5 == 0) Console.WriteLine();
    /*for (double n = 2.0; n <= 12.0; n += 0.5)
    {
        Console.WriteLine($"n = {n:F1}");
        //if (i >= 4) Console.WriteLine($"b = {p}");
    }*/
//}
//Console.WriteLine($"{p}");
int y = n;
int q1 = r1(y);
static int r1(int a)
{
    int e = 0;
    while (a > 0)
    {
        int d = a % 10;
        if (d > e)
        {
            e = d;
        }
        a /= 10;
    }
    return e;
}

/*static int r2(int r, int d)
{
    int c = 0;
    int e = r;
    while (e > 0)
    {
        if (e % 10 == d)
        {
            c++;
        }
        e /= 10;
    }
    return c;
}*/


Console.WriteLine($"{q1}");

//Console.WriteLine(b / a);
//+Console.WriteLine($"{RR(n)}");
/*for (int i = a; i >= b; i--)
{
    Console.WriteLine($"{Math.Sqrt(i)}");
}

/*int j = 100;
while (j >= 80)
{
    Console.WriteLine(j);
    j--;
}

int k = 100;
do
{
    Console.WriteLine(k);
    k--;
} while (k >= 80);
}
/*else
{
Console.WriteLine("uu");
}*/

/*if (g)
{
    bool w = true;
    foreach (int d in divisors)
    {
        if (d != n)
        {
            if (!w) Console.Write(" + ");
            Console.Write(d);
            w = false;
        }
    }
    Console.WriteLine();
}
else
{
    Console.WriteLine($"{p}");
}

/*if (y == 11)
{
    r = "Валет";
}
else if (y == 12)
{
    r = "Дама";
}
else if (y == 13)
{
    r = "Король";
}
else if (y == 14)
{
    r = "Туз";
}
else
{
    r = "0";
}

/*if (a < b & a < c)
{
    a = a;
}
else if (b < a & b < c)
{
    a = b;
}
else if (c < a & c < b)
{
    a = c;
}*/

/*if ((a < b & a > c) || (a < c & a > b))
{
    a = a;
}
else if ((b > a & b < c) || (b < a & b > c))
{
    a = b;
}
else if ((c > a & c < b) || (c < a & c > b))
{
    a = c;
}*/

/*if ((d < e & d > f) || (d < f & d > e))
{
    b = d;
}
else if ((e > d & e < f) || (e < d & e > f))
{
    b = e;
}
else if ((f > d & f < e) || (f < d & f > e))
{
    b = f;
}*/

//double min = (a + b) / 6;
//Console.WriteLine($"{r}, {e}.");

/*if (a < min)
{
    Console.WriteLine($"min = {a}.");
}
else
{
    Console.WriteLine($".");
}

Console.WriteLine($"{max}.");
Console.WriteLine($"{r}.");*/
