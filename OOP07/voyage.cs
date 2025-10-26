using System;

namespace OOP07
{
    class voyage
    {
        public string city{ get; private set; }
        public int passengers { get; private set; }
        public int numberOfCars { get; private set; }
        int y = 1;
        public voyage (string City, int Passengers, int NumberOfCars)
        {
            city = City;
            passengers = Passengers;
            numberOfCars = NumberOfCars;
        }
        public void ShofInfo()
        {
            Console.WriteLine($"у твоего рейса город: {city} количество пассажиров: {passengers} число вагонов: {numberOfCars}");
        }
    }
}