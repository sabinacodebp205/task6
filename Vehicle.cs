class Vehicle
{
    private string brand;
    private string model;
    private int year;

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Year
    {
        get { return year; }
        set
        {
            if (value < 1900)
            {
                Console.WriteLine("Year 1900-dən kiçik ola bilməz!");
            }
            else
            {
                year = value;
            }
        }
    }

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public virtual string GetInfo()
    {
        return $"{Brand} {Model} {Year}";
    }
}

class Car : Vehicle
{
    private string fuelType;
    private int doorCount;

    public string FuelType
    {
        get { return fuelType; }
        set { fuelType = value; }
    }

    public int DoorCount
    {
        get { return doorCount; }
        set { doorCount = value; }
    }

    public Car(string brand, string model, int year, string fuelType, int doorCount)
        : base(brand, model, year)
    {
        FuelType = fuelType;
        DoorCount = doorCount;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $" | Fuel: {FuelType}, Doors: {DoorCount}";
    }
}
class Motorcycle : Vehicle
{
    private string fuelType;
    private int engineSize;

    public string FuelType
    {
        get { return fuelType; }
        set { fuelType = value; }
    }

    public int EngineSize
    {
        get { return engineSize; }
        set { engineSize = value; }
    }

    public Motorcycle(string brand, string model, int year, string fuelType, int engineSize)
        : base(brand, model, year)
    {
        FuelType = fuelType;
        EngineSize = engineSize;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $" | Fuel: {FuelType}, Engine: {EngineSize}cc";
    }
}
using System.Collections.Generic;

class Garage
{
    private List<Vehicle> vehicles = new List<Vehicle>();

    public void AddVehicle(Vehicle v)
    {
        vehicles.Add(v);
    }

    public void ShowAllVehicles()
    {
        foreach (var v in vehicles)
        {
            Console.WriteLine(v.GetInfo());
        }
    }
}
