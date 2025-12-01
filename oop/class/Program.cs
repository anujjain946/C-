
using System;

/*
*OBJECT
*An object is a real instance of a class.
*/

Car c1 = new Car();
c1.brand = "BMW";
c1.Drive();



/*
*CLASS
*A class is a blueprint/template.
*/

class Car
{
    public string brand;
    public void Drive()
    {
    	Console.WriteLine("Car "+ brand);
        Console.WriteLine("Car is running");
    }
}

