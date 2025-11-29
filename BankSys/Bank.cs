using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSys
{
    static class BankStorage
    {
        public static Bank[] Cards = new Bank[100];
        public static int Count = 0;
    }
    internal class Bank
    {

        

        public string FinCode { get; protected set; }

        public string CardNumber { get; protected set; }

        public string Date { get;  set; }

        public int Cvv { get; protected set; }

        public decimal Balanced { get; protected set; }

      

        public void BankMenu()
        {
            while (true)
            {
                Console.WriteLine("1.FinKod Ile Bank kart elave et");
                Console.WriteLine("2.Bank kartinda duzelis et");
                Console.WriteLine("3.Butun vetandaslarin Bank Kartlarin goster");
                Console.WriteLine("4.Vetandas finkoduna esasen kartlari goster");
                Console.WriteLine("0.Geri qayidin");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    AddBank();
                }
                else if (choice == "2")
                {
                    CardUptade();
                }
                else if (choice == "3")
                {
                    CardAll();

                }
                else if(choice == "4")
                {
                    FinSeach();
                }
                else if (choice == "0")
                {
                    break;
                }
            }

        }

        private void FinSeach()
        {
            Console.Write("FinKod: ");
            string  fin = Console.ReadLine();
            bool find = false;

            for (int i = 0; i < BankStorage.Count; i++)
            {
                if (BankStorage.Cards[i].FinCode == fin)
                {
                    var f = BankStorage.Cards[i];
                    Console.WriteLine($"Kart Nomreso : {f.CardNumber,-8} || Tarix : {f.Date,-5} || Balans: {f.Balanced,-5}");
                    find = true;
                    break;
                }
            }
            if (!find)
            {
                Console.WriteLine("Kart Tapilmadi");
                return;
            }
        }

        static void CardAll()
        {
            for (int i = 0; i< BankStorage.Count; i++)
            {
                var allB = BankStorage.Cards[i];
                Console.WriteLine($"FinKod: {allB.FinCode,-5} || Kart Nomresi: {allB.CardNumber,-8} ||  Tarix: {allB.Date,-5} || Balans: {allB.Balanced}");
            }
        }

        private void CardUptade()
        {
            Console.Write("FinKod");
            string fin = Console.ReadLine();

            Console.Write("Kart Nomresi");
            string card = Console.ReadLine();

            for ( int i = 0; i < BankStorage.Count; i++ )
            {
                if (BankStorage.Cards[i].FinCode == fin  && BankStorage.Cards[i].CardNumber == card)
                {
                    Console.Write("Yeni tarix yazin: ");
                    BankStorage.Cards[i].Date = Console.ReadLine();

                    Console.Write("Cvv yaz: ");
                    BankStorage.Cards[i].Cvv =int.Parse( Console.ReadLine());

                    Console.WriteLine("Kart Yenilendi");
                    return;
                }
            }


        }

        static void AddBank()
        {
            Console.Write("FinKod: ");
            var fin = Console.ReadLine();

            bool find = false;
            for (int i = 0; i < UserStorage.Count; i++)
            {
                if (UserStorage.Users[i].FinCode == fin)
                {
                    find = true;
                }
                
            }
            if (!find)
            {
                Console.WriteLine("FinKod Tapilmadi");
                return;
            }

            Console.Write("Kart Nomresi 16(reqem olamlidir:)");
                string card = Console.ReadLine();

                Console.Write("Exp (MM/YY): ");
                string exp = Console.ReadLine();

                Console.Write("CVV: ");
                 var cvv = int.Parse(Console.ReadLine());

                BankStorage.Cards[BankStorage.Count++] = new Bank()
                {
                    FinCode = fin,
                    CardNumber = card,
                    Date = exp,
                    Cvv = cvv,
                    Balanced = 0

                };



            
            Console.WriteLine("Kart Ugurla Elave Edildi");

        }
    }
    

}
