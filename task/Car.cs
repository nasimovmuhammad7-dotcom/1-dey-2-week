namespace task;

 class Car
{
    string Make = "";
    string Model = "";
    int Year =0;
    double Mileage =0;
    double Fuel;

    public Car(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        Mileage = 0;
        Fuel = 0;
    }

    public void Drive(double miles)
    {
        double fuel = miles * 10;

        if(Fuel < fuel)
        {
            System.Console.WriteLine("There is fuel");
        }
        else
        {
            Fuel -=fuel;
            Mileage += miles;
        }
    }

    public void AddFuel(double gallons)
    {
        Fuel += gallons;
        Console.WriteLine($"{gallons} fuel added");
    }

}
