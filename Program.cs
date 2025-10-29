namespace FattorialeDecrescente
{
    internal class Program
    {
        static int FattorialeD(int n) {
            int m = 1;

            for (int i = 1; i <= n; i++) {

                m = m * i;

            }

            return m;
        }

        static int Somma(int n) {
            int s = 0;

            for (int i = n; i >= 1; i--)  {
                s = s + FattorialeD(i);
            }

            return s;
        }
        static void Main(string[] args)
        {
            int n;

            Console.WriteLine("Dimmi un numero");
            n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(Somma(n));
        }
    }
}
