internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Son 1 kiriting:");
        int son1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Amalni kiriting:");
        string amal = Console.ReadLine();

        Console.Write("Son 2 ni kiriting:");
        int son2 = Convert.ToInt32(Console.ReadLine());

        if (amal == "+")
        {
            Console.WriteLine($"{son1} + {son2} = {son1 + son2}");
        }

        else if (amal == "-")
        {
            Console.WriteLine($"{son1} - {son2} = {son1 - son2}");
        }

        else if (amal == "*")
        {
            Console.WriteLine($"{son1} * {son2} = {son1 * son2}");
        }

        else if (amal == "/")
        {
            Console.WriteLine($"{son1} / {son2} = {son1 / son2}");
        }

        Console.WriteLine("Kelin mashq qilamiz siz ixtiyoriy musbat butun son kiritasiz\nMen siz kiritgan songacha bo'lgan barcha sonlar yig'indisini hisoblayman!");
        Console.Write("Ixtiyoriy musbat son kiriting:");
        int n1= Convert.ToInt32(Console.ReadLine());

        int bosqich = n1 * (n1 + 1);
        int bosqich1 = bosqich / 2;

        Console.WriteLine($"Siz kiritgan {n1} nigacha bo'lgan jami yig'indi {bosqich1} ga teng!");

        Console.WriteLine("Kiritgan soningiz toq yoki juft ekanini topaman ishonmasangiz sinab kuring!");
        Console.Write("Son kiriting:");
        int sonn=Convert.ToInt32(Console.ReadLine());

        if (sonn%2==0 )
        {
            Console.WriteLine($"Siz kiritgan {sonn} \nJuftdir!");
        }
        else
        {
            Console.WriteLine($"Siz kiritgan {sonn} \nToqdir!");
        }
    }
}