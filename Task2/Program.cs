class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car()
        {
            Brand = "BMW",
            Speed = 280,
            Seats = 6
        };

        // Motorcycle object
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Duke",
            Speed = 220,
            HasCarrier = true
        };

        // Demonstrate base class methods (reusability)
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}