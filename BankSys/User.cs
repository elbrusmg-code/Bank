using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BankSys
{

    static class UserStorage
    {
        public static User[] Users = new User[100];
        public static int Count = 0;
        public static int _userId = 1;

    }
    internal class User
    {
        
    


        public int Id { get; set; }
        public string FinCode { get; set; }
        public string Name { get; set; }

        public string Surname { get; set; }

        public DateTime BirthDate { get; set; }

        
    
       public void StateMenu()
        {
            while (true)
            {
                Console.WriteLine("\n*** BANK ***");
                Console.WriteLine("1.Vetandas elave et");
                Console.WriteLine("2.Vetandasa duzelis et");
                Console.WriteLine("3.Vetandaslari goster");
                Console.WriteLine("4.Finkoduna gore vetandasi gorset");
                Console.WriteLine("5.vetandasi sil");
                Console.WriteLine("0.Geri qyaidin");
                Console.Write("Secim: ");
                 string choice = Console.ReadLine();
                if(choice == "1")
                {
                    AddUser();
                }
                else if(choice == "2")
                {
                    UptadeUser();
                }
                else if (choice == "3")
                {
                    UserAll();
                }
                else if (choice == "4")
                {
                    ShowAllFin();
                }
                else if (choice == "5")
                {
                    UserDelete();
                }
                else if (choice == "0")
                {
                    return;
                }
               
            }
        }

        static void UserDelete()
        {
            Console.Write("Vetandas Id yaz:");
            var id = int.Parse(Console.ReadLine());
            bool found = false;
            for (int i = 0;i< UserStorage.Count;i++)
            {
                if (UserStorage.Users[i].Id == id)
                { 
                    found = true;
                    var deleteUser = UserStorage.Users[i];
                    for (int j = i;j< UserStorage.Count-1;j++)
                    {
                        UserStorage.Users[j] = UserStorage.Users[j + 1];

                    }
                    UserStorage.Users[UserStorage.Count - 1] = default;
                    UserStorage.Count--;
                    Console.WriteLine($"Vetandas {deleteUser.Name} Silindi");
                }



            }
            if (!found)
                Console.WriteLine("Bu ID üzrə vətəndaş tapılmadı.");
        }

        static void ShowAllFin()
        {
            Console.Write("FinKod: ");
            string fin = Console.ReadLine();
            bool found = false;

            for (int i = 0; i<UserStorage.Count;i++)
            {
                if (UserStorage.Users[i].FinCode == fin)
                {
                    var f = UserStorage.Users[i];
                    Console.WriteLine($" {f.Id} {f.FinCode} {f.Name} {f.Surname}");
                    found = true;
                    break;
                }
            }
            if (!found) Console.WriteLine("Bu FinKod ile vetandas yoxdur");
        }

        static void UserAll()
           {
            for(int i = 0; i< UserStorage.Count;i++)
            {
                var all = UserStorage.Users[i];
                Console.WriteLine($"#Id : {all.Id,-3} || Finkod: {all.FinCode,-5} ||  Adi: {all.Name,-4} || Soyadi: {all.Surname,-4} ||");
            }
           }

        static void UptadeUser()
        {
            Console.Write("Deyismek Istediyiniz Id yazin");
            //var id = int.Parse(Console.ReadLine());
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlis Id");
                return;
            }
            for ( int i = 0; i <UserStorage.Count; i++)
            {
                if (UserStorage.Users[i].Id == id)
                {
                    Console.Write($" Deyismek ISTEDIYINDEN eminsen? {UserStorage.Users[i].Name} ? h/y");
                    var input = Console.ReadLine();
                    if (input == "h")
                    {
                        Console.Write("Yeni Ad daxil edin: ");
                        var name = Console.ReadLine();
                        UserStorage.Users[i].Name = name;
                    }

                    Console.Write("Soyadı dəyişmək istəyirsiniz? (h/y): ");
                    input = Console.ReadLine();
                    if (input == "h")
                    {
                        Console.Write("Yeni soyad: ");
                        UserStorage.Users[i].Surname = Console.ReadLine();
                    }
                    Console.Write("Doğum tarixini dəyişmək istəyirsiniz? (h/y): ");
                    input = Console.ReadLine();

                    if (input == "h")
                    {
                        Console.Write("Yeni Tarix ");
                        if(DateTime.TryParse(Console.ReadLine(), out DateTime date))
                        {
                            int age = DateTime.Now.Year - date.Year;
                            if (age <= 18)
                            {
                                Console.WriteLine("18 yasdan asagi ola bilmez");
                                return;
                            }
                            UserStorage.Users[i].BirthDate = date;
                        }
                        Console.WriteLine("Ugurla Yenilendi");
                        return;
                    }



                }
                Console.WriteLine("Id tapilmadi");
            }
            
        }

        static void AddUser()
        {
            Console.Write("FinKod: ");
            string fin = Console.ReadLine();

            Console.Write("Ad: ");
            string name = Console.ReadLine();

            Console.Write("Soyad: ");
            string surname = Console.ReadLine();

            Console.Write("Dogum Tarixi: ");
            DateTime birth = DateTime.Parse(Console.ReadLine());

            UserStorage.Users[UserStorage.Count++] = new User
            {
                FinCode = fin,
                Name = name,
                Surname = surname,
                BirthDate = birth,
                Id = UserStorage._userId++};

            Console.WriteLine("Elave Olundu");

        }
    }
    
}
