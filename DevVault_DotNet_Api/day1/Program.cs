// Console.Write("Emp name: ");
// string emp_name = Console.ReadLine();
// Console.Write("Emp role: ");
// string emp_role = Console.ReadLine();
// Console.Write("Emp age: ");
// // string emp_age = Console.ReadLine();
// int emp_age = checkFn("Age");
// Console.Write("Emp Exp: ");
// // string emp_exp = Console.ReadLine();
// int emp_exp = checkFn("emp_exp");
// Console.Write("Emp Salary: ");
// // string emp_salary = Console.ReadLine();
// int emp_salary = checkFn("emp_salary");
// const bool emp_status = true; 

// // int checkFn(string val)
// // {
// //     if(int.TryParse(val, out int result))
// //     {
// //         return result;
// //     } else
// //     {
// //         return 0;
// //     }
// // };

// int checkFn(string val)
// {
//     while(true)
//     {
//         string inp = Console.ReadLine();
//         if(int.TryParse(inp, out int res) && res >= 0)
//         {
//             return res;
//         };
//         Console.Write($"Invalid {val} enter agian: ");
//     };
// }
// ;

// Console.WriteLine("Emp Details");
// Console.WriteLine($"Name: {emp_name}");
// Console.WriteLine($"Role: {emp_role}");
// Console.WriteLine($"Age: {emp_age}");
// Console.WriteLine($"Exp: {emp_exp}");
// Console.WriteLine($"Salary: {emp_salary}");
// Console.WriteLine($"Status: {emp_status}");


decimal basic = 10000;
decimal allowance = 5000;
decimal bonus = basic;
decimal CTC = (basic + allowance) * 12;
decimal tax = 0.06m;
decimal medicalInsurence = 2000;
decimal totalTaxDidection = (basic + allowance) * tax;
decimal totalDidection = totalTaxDidection + medicalInsurence;
decimal inhandSalary = (basic + allowance + bonus) - totalDidection;

Console.WriteLine($"The Basic {basic}");
Console.WriteLine($"The Allowance {allowance}");
Console.WriteLine($"This year bonus {bonus}");
Console.WriteLine($"The tax didection {totalDidection}");
Console.WriteLine($"The total in hand {inhandSalary}");
Console.WriteLine($"Your CTC {CTC}");

