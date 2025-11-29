
namespace BankSys
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n*** BANK System ***");
                Console.WriteLine("1.Dovlet");
                Console.WriteLine("2.Bank");
                Console.WriteLine("3.Exit");
                Console.Write("Secim: ");

                string cmd = Console.ReadLine();
                if(cmd == "1")
                {
                    User state = new User();
                    state.StateMenu();
                }
                else if(cmd == "2")
                {
                    Bank bankM = new Bank();
                    bankM.BankMenu();
                }
                else if (cmd == "3")
                {
                    break;
                }
            }
        }

      
    }
}
