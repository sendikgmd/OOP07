using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP07
{
    partial class Database
    {
        private static List<voyage> _trip = new List<voyage>();

        public void Work()
        {
                ShowTrip();
        }
        

        private static bool ShowTrip()
        {
            bool IsFinisch = false;

            while (IsFinisch == false)
            {
                int input;
                string UserInput;
                int passengers;

                voyage();
                Console.Clear();
                Console.WriteLine("привет!Ты сегодня создаёшь рейс" +
                                  "\nпервый шаг у нас рейсы с Москвы напиши город в который хочешь направить");
                UserInput = Console.ReadLine();

                if (UserInput == "москва" || UserInput == "Москва")
                {
                    Console.WriteLine("нельзя сделать рейс с Москвы в Москву");
                    return false;
                }

                Random random = new Random();
                passengers = random.Next(0, 10001);

                Console.WriteLine($"сегодня пассажиров: {passengers}");

                Console.WriteLine($"сколько вагонов добавить?(напиши их число вместимость 1000 человек)");
                input = Convert.ToInt32(Console.ReadLine());

                int vagons = passengers / 10;

                if (vagons <= input * 100)
                {
                    Console.WriteLine("молодец!ты создал рейс");
                    voyage voyage = new voyage(UserInput, passengers, input);
                    _trip.Add(voyage);

                }
                else
                {
                    Console.WriteLine("ты сделал неправельно поэтому мы сделали наименьшее правельное количество вагонов");
                    input = vagons;
                    voyage voyage = new voyage(UserInput, passengers, input);
                    _trip.Add(voyage);
                }
            }

            return true;
        }

        private static void voyage()
        {
            if (_trip.Count == 0)
            {
            }
            else
            {
                foreach (var voyage in _trip)
                {
                    voyage.ShofInfo();

                }
            }
        }
    }
}