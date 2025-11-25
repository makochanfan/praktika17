class Program
{
    static void Main()
    {
       
        var c1 = new Color(108, 214, 20);
        var c2 = c1;
        c2.R = 100;
        Console.WriteLine(c1);
        Console.WriteLine(c2);


       
        var order1 = new Order { Id = 1771, Total = 1300.50m };
        var order2 = order1;
        order2.Total = 2000.00m;
        Console.WriteLine(order1.Total);

     
        var f = new File { Permissions = FileAccess.Read | FileAccess.Write };
        Console.WriteLine(f.CanRead());
        Console.WriteLine(f.CanWrite());

        
        var w1 = new Weather { City = "moskva", Temperature = 66 };
        var w2 = new Weather { City = "saransk", Temperature = null };
        Console.WriteLine(w1);
        Console.WriteLine(w2);
        Console.WriteLine(w2.Temperature ?? -100);

       
        var emp = new Employee
        {
            Name = "kot",
            HireDate = new DateTime(2027, 6, 15),
            Status = EmploymentStatus.Active
        };
        Console.WriteLine(emp.GetYearsWorked());
        emp.HireDate = null;
        Console.WriteLine(emp.GetYearsWorked());
        Console.WriteLine(emp);
    }
}