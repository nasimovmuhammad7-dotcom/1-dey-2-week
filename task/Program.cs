using task;

   //Person p = new Person();
//
   //         p.FirstName = "Karimov";
   //         p.LastName = "Hasan";
   //         p.Age = 17;
   //         p.Address = "Dushanbe";
//
   //         Console.WriteLine($"My name is"+p.GetFullName());
   //         Console.WriteLine("My birth year" + p.GetBirthYear());



//task2
//Rectangle r = new Rectangle();
//
//  
//
//   r. Width = 10;
//   System.Console.WriteLine($"Width = {r.Width}");
//  r.Haight = 5;
//System.Console.WriteLine($"Height = {r.Haight}");
//Console.WriteLine(r.Area());

//task2
//Student s1 = new  Student()
//{
//    Name = "Shahrom Sharipov",
//    GradeLevel=9,
//    TestScores=new int[]{75,80,85},
//};
//Student s2 = new  Student()
//{
//    Name = "Emomov Manuchehr",
//    GradeLevel=10,
//    TestScores=new int[]{70,75,80},
//};
//
//Student s3 = new  Student()
//{
//    Name = "Aminjonova  Shahzoda",
//    GradeLevel=11,
//    TestScores=new int[]{95,94,96},
//};
//Student s4 = new  Student()
//{
//    Name = "Qudratzoda Muhmmad",
//    GradeLevel=8,
//    TestScores=new int[]{95,90,94},
//};
//
//Student s5 = new  Student()
//{
//    Name = "Iskandarzoda Hadyatullo",
//    GradeLevel=11,
//    TestScores=new int[]{95,98,97},
//};
//
//Student[] students = { s1, s2, s3, s4, s5 };
//
//foreach(Student s in students)
//{
//     double avg = s.GetAvarage();
//
//      if (avg > 85)
//    {
//        Console.WriteLine($"Congratulations {s.Name} on achieving above average scores ({avg}) in grade {s.GradeLevel}!");
//        Console.WriteLine("Keep up the good work!");
//    }
//    else if (avg < 70)
//    {
//        Console.WriteLine($"{s.Name}, if you're having difficulties with your studies, don't hesitate to seek help.");
//        Console.WriteLine($"Your current average score is {avg} in grade {s.GradeLevel}.");
//    }
//    else
//    {
//        Console.WriteLine($"Congratulations {s.Name} on achieving an average score of {avg} in grade {s.GradeLevel}!");
//        Console.WriteLine("Keep working hard for even better results!");
//    }
//
//    System.Console.WriteLine("--------------------------------------------------------------------------------------");
//}

// task4
Car myCar = new Car("Toyota", "Camry", 2022);

Console.WriteLine($"Make: {myCar.Make}");
Console.WriteLine($"Model: {myCar.Model}");
Console.WriteLine($"Year: {myCar.Year}");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

myCar.Drive(100);
myCar.AddFuel(10);

Console.WriteLine("\nAfter the trip and refueling:");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");