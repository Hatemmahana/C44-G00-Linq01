namespace C44_G00_Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicity Typed Local Variable [ Var - Dynamic ]

            #region Var
            // Using in Local Not in Class Or Generics

            //string Data = "Rana";
            //var Data = "Rana";
            //The Var Can Detect The DataType Of Variable At Compliation Time Based On Intial Value 
            // var x; Invalid
            // Var x = Null ; Invalid 
            //Data = null; 
            //Data = 5;
            // You Can Not Change Variable DataType After Intialiazation

            #endregion

            #region Dynamic
            //dynamic Data = "Rana";
            // CLR=> Will Detect Datatype of Variable At RunTime
            // Based on It is Last Assigned Value
            // 
            //dynamic x; //Valid    //Can Delclare Variable With Dynamic Without Intialization

            //dynamic y = null ;   //Can Be Intialize With Null

            //DAta = 5 ;
            //DAta = True;      //After Intialization , You Can Change Dataype Of Variable 

            #endregion


            #endregion


            #region Anonymous Type


            // Employee employee01 = new Employee() { Id = 10, Name = "Rana", Salary = 1000 };
            //var employee01 = new { Id = 10, Name = "Rana", Salary = 1000 };
            //Console.WriteLine(employee01.GetType().Name);

            // employee01.Salary = 2000; // Invalid

            // var employee02 = new { Id = employee01.Id, Name = employee01.Id, Salary = 2000 };
            //var employee02 = employee01 with { Salary = 2000 };

            // var employee02 = new { Id = 20, Name = "Nada", Salary = 5000 };
            // Console.WriteLine(employee02.GetType().Name);

            // var employee03 = new { Id = 30, Name = "Sara", Salary = 4000 };
            // Console.WriteLine(employee03.GetType().Name);


            #endregion

            #region What is LINQ

            #endregion

            #region LINQ Syntax
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            #region Fluent Syntax 

            // 1- Call LINQ Oprerators as Static Method 
            // Var OddNumbers = Enumerable.Where(Numbers, X => X % 2 == 1);

            // 2- Call LINQ Operators As Extentions Method [ Recommended]
            // Var OddNumbers = Number.Where(X => X % 2 == 1);

            //foreach (var item in Oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Query Syntax 
            //var OddNumbers = from n in numbers where n % 2 == 1 select n;

            //foreach (var item in OddNumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion

            #region LINQ Execution Ways

            #region 1-Deferred Execution
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var OddNumbers = numbers.Where(X => X % 2  == 1);
            //numbers.AddRange(11, 12, 13, 14, 15, 16, 17, 18);
            //foreach (var number in OddNumbers)
            //{
            //    Console.WriteLine(number);
            //}

            #endregion

            #region 2-Immediate Execution
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //List<int> OddNumbers = numbers.Where(X => X % 2 == 1).ToList();
            //numbers.AddRange(11, 12, 13, 14, 15, 16, 17, 18);
            //foreach (var number in OddNumbers)
            //{
            //    Console.WriteLine(number);
            //}

            #endregion

            #endregion

            #region Data Setup
            //  Console.WriteLine(ListGenerator.ProductsList[0]);

            #endregion
            #region Filtration Operators - Where

            #region Example01 - Get Products Out Of Stock

            // Fluent Syntax [Extention]

            //var Result = ListGenerator.ProductsList.Where(X => X.UnitsInStock == 0);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            // Query Syntax 

            //var Result = from P in ListGenerator.ProductsList where P.UnitsInStock == 0 select P;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Example02 - Get Elements In Stock And In Category Meat / poulty
            // Fluent Syntax

            //var Result = ListGenerator.ProductsList.Where(X => X.UnitsInStock > 0 && X.Category == "Meat/Poulty");

            // Query Syntax 

            //var Result = from p in ListGenerator.ProductsList
            //             where p.UnitsInStock > 0 && p.Category == "Meat/Poultry"
            //             select p;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Indexed Where

            //var Result = ListGenerator.ProductsList.Where((P, I) => I < 10 && P.UnitsInStock == 0);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #endregion
            #region  Find all products that are out of stock.
            //var result = ListGenerator.ProductsList.Where(x => x.UnitsInStock == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region  Find all products that are in stock and cost more than 3.00 per unit.
            //var result = ListGenerator.ProductsList.Where(x => x.UnitsInStock>0 && (double) x.UnitPrice>=3.+00);
            // foreach (var item in result) 
            // { 
            // Console.WriteLine(item);
            // }
            #endregion
            #region  Returns digits whose name is shorter than their value.
          
            //var res = ListGenerator.ProductsList.Where((digit, index) => digit.ProductName.Length < index);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

        }
    }
}
