namespace Aula02EC
{

   public class program
   {


       public static void Main()
        {

            Console.WriteLine("=======Verificador de números Pares ou Ímpares=======");
            Console.WriteLine("Digite um número: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int result = number % 2;

            if (result == 0)
            {
                Console.WriteLine("O número é par.");
            }
            else
            {
                Console.WriteLine("O número é ímpar.");
            }


        }







   }


}

