using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using static SssionLINQ02.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace SssionLINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EX01
            //  LINQ - Restriction Operators ><
            //1.Find all products that are out of stock.
            //2.Find all products that are in stock and cost more than 3.00 per unit.
            //var result = ProductList.Where(P => P.UnitsInStock == 0);
            //foreach (var unit in result) { Console.WriteLine($"{unit}"); }
            //var result = from p in ProductList
            //             where p.UnitsInStock == 0
            //             select p;

            ////var result = ProductList.Where(P => P.UnitPrice > 3);
            ////var result = from p in ProductList
            ////             where p.UnitPrice > 3
            ////             select p;
            //foreach (var unit in result) { Console.WriteLine($"{unit}"); }
            #endregion

            #region EX02
            // LINQ - Element Operators
            //1.Get first Product out of Stock
            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is
            //returned. 
            //var result= ProductList.FirstOrDefault(P=>P.UnitsInStock==0);
            //            Console.WriteLine(result);
            //var result = (from p in ProductList
            //              where p.UnitsInStock == 0
            //              select p).FirstOrDefault();
            ////Console.WriteLine(result);
            //var result = ProductList.FirstOrDefault(P=>P.UnitPrice>1000);
            //Console.WriteLine(result?.ProductName ?? "No product found with price > 1000."); var result = (from p in ProductList
            //                                                                                               where p.UnitPrice > 1000
            //                                                                                               select p).FirstOrDefault();

            //Console.WriteLine(result != null
            //    ? $"{result.ProductName} | Price: {result.UnitPrice} | Stock: {result.UnitsInStock}"
            //    : "No product found with price > 1000."); 
            #endregion

            #region  EX03
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //// var result = Arr.Count(P=>P%2 !=0);
            //// Console.WriteLine(result);
            //var result = (from n in Arr
            //              where n % 2 != 0
            //              select n).Count();

            //Console.WriteLine(result); 
            #endregion

            #region EX04

            ////2.Get the total of the numbers in an array. 
            ////Int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            ////var result = Arr.Sum();
            ////Console.WriteLine(result);


            //var result = (from n in Arr
            //              select n).Sum();
            //Console.WriteLine(result); 
            #endregion

            #region EX05
            // //3. Get the total number of characters of all words in dictionary_english.txt (Read 
            // //dictionary_english.txt into Array of String First).
            //string[] words = {"Mohamed","Ahmed","Mona" };
            // //var result=words.Sum(x => x.Length);
            // //Console.WriteLine(result);

            // var result = (from w in words
            //               select w.Length).Sum();

            // Console.WriteLine(result); 
            #endregion

            #region EX06
            //            4.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into
            //Array of String First)

            //     string[] words = { "Mohamed", "Ahmed", "Mona" };
            //var result=words.Min(x => x.Length);
            //     Console.WriteLine($"{result}");

            //var result = (from w in words
            //              select w.Length).Min();

            //Console.WriteLine($"{result}"); 
            #endregion

            #region EX07
            //5.Get the total units in stock for each product category.
            //var result = ProductList.Where(p => p.UnitsInStock > 0);

            //foreach (var unit in result)
            //{
            //    Console.WriteLine($"{unit.ProductName} - {unit.UnitsInStock}");
            //        //}
            //        var result =
            //from p in ProductList
            //where p.UnitsInStock > 0
            //select new
            //{
            //    p.ProductName,
            //    p.UnitsInStock
            //};

            //        foreach (var unit in result)
            //        {
            //            Console.WriteLine($"{unit.ProductName} - {unit.UnitsInStock}");
            //        } 
            #endregion

            #region EX08
            //var result = ProductList.GroupBy(P => P.Category)
            //    .Select(x =>new { x.Key, CheapestProduct=x.OrderBy(p => p.UnitPrice)
            //    .FirstOrDefault() });
            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //}


            //var result = from p in ProductList
            //             group p by p.Category into g
            //             select new
            //             {
            //                 Category = g.Key,
            //                 CheapestProduct = g.OrderBy(p => p.UnitPrice).FirstOrDefault()
            //             };
            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region EX09
            ////7.Get the products with the cheapest price in each category(Use Let)

            //var result = from p in ProductList
            //             group p by p.Category into g
            //             let cheapestPrice = g.Min(x => x.UnitPrice)   
            //             from prod in g
            //             where prod.UnitPrice == cheapestPrice        
            //             select new
            //             {
            //                 Category = g.Key,
            //                 ProductName = prod.ProductName,
            //                 Price = prod.UnitPrice
            //             };
            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region EX010
            //8.Get the average price of each category's products.
            //       var result = ProductList
            //.GroupBy(p => p.Category)
            //.OrderBy(q => q.Key)
            //.Select(q => new
            //{
            //    Category = q.Key,
            //    CategoryAVG = q.Average(x => x.UnitPrice)
            //});
            //       foreach (var item in result) { Console.WriteLine(item); }

            //var result = from p in ProductList
            //             group p by p.Category into g
            //             orderby g.Key
            //             select new
            //             {
            //                 Category = g.Key,
            //                 CategoryAVG = g.Average(x => x.UnitPrice)
            //             };
            //foreach (var item in result) { Console.WriteLine(item); } 
            #endregion

            //LINQ - Ordering Operators
            #region EX011

            //1.Sort a list of products by name
            //var result = ProductList.OrderBy(x => x.ProductName);
            //foreach (var item in result) { Console.WriteLine($"{item}"); }

            //        var result =
            //from p in ProductList
            //orderby p.ProductName
            //select p;

            //        foreach (var item in result) { Console.WriteLine(item); } 
            #endregion

            #region EX012

            //2.Sort a list of products by units in stock from highest to lowest.


            //        var result = ProductList
            //  .OrderByDescending(p => p.UnitsInStock);

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");
            //        }

            //        var result =
            //from p in ProductList
            //orderby p.UnitsInStock descending
            //select p;

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");
            //        }

            //        طريقه تانيه


            //             var result = ProductList
            //        .GroupBy(P => P.ProductName)
            //        .Select(g => new
            //        {
            //            ProductName = g.Key,
            //            MaxUnitsInStock = g.Max(p => p.UnitsInStock)
            //        })
            //        .OrderByDescending(x => x.MaxUnitsInStock);

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine($"{item.ProductName} - {item.MaxUnitsInStock}");
            //        } 
            #endregion

            #region EX013
            //            3.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            // //string[] Arr = {“zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine”};
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            // //var result = Arr
            // //    .OrderBy(word => word.Length)
            //    .ThenBy(word => word);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //        var result =
            //from word in Arr
            //orderby word.Length, word
            //select word;

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine(item);
            //        } 
            #endregion

            #region EX014
            //4.Sort a list of products, first by category, and then by unit price, from highest to lowest
            //var result=ProductList.OrderBy(x => x.Category)
            //    .ThenByDescending(P=>P.UnitPrice);
            //foreach (var item in result) { Console.WriteLine(item); }

            //var result = from p in ProductList
            //             orderby p.Category, p.UnitPrice descending
            //             select p;
            //foreach (var item in result) { Console.WriteLine(item); } 
            #endregion

            #region EX015

            //5.Sort first by-word length and then by a case -insensitive descending sort of the words in an
            //array. //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //    string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            ////       var result = Arr.OrderBy(P => P.Length)                            
            ////.ThenByDescending(P => P, StringComparer.OrdinalIgnoreCase);
            ////       foreach (var item in result)
            ////       {
            ////           Console.WriteLine(item);
            ////       }

            //var result = from P in Arr
            //             orderby P.Length, P.ToLower() descending
            //             select P;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion


            #region EX016
            /*6. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in
            the original array.
            string [] Arr = {“zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine”}*/
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            ////   var result = Arr.Where(w => w.Length > 1 && w[1] == 'i') 
            ////.Reverse();                               
            ////   foreach (var word in result)
            ////   {
            ////       Console.WriteLine(word);
            ////   }

            //var result = (from w in Arr
            //              where w.Length > 1 && w[1] == 'i'
            //              select w).Reverse();

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //} 
            #endregion


            ////LINQ – Transformation Operators
            #region EX017
            ////1.Return a sequence of just the names of a list of products
            //var rresult = ProductList.Select(P => P.ProductName);
            //foreach (var product in rresult) { Console.WriteLine(product); }

            //var rresult = from P in ProductList
            //              select P.ProductName;

            //foreach (var product in rresult)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion


            #region EX018
            // 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array
            //(Anonymous Types).
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry"}
            //        string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };


            //        //var result = words.Select(P => new {Upper=P.ToUpper(),Lower=P.ToLower()});
            //        //foreach (var word in result) { Console.WriteLine(word); }

            //        var result =
            //from P in words
            //select new
            //{
            //    Upper = P.ToUpper(),
            //    Lower = P.ToLower()
            //};
            //

            //      foreach (var word in result) { Console.WriteLine(word); }

            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(P => P.ToLower());
            //var result2 = words.Select(P => P.ToUpper());
            //foreach (string word in result) { Console.WriteLine($"Lower={ word}"); }
            //foreach (string word in result2) { Console.WriteLine($"Upper={word}"); } 
            #endregion

            #region EX019

            //            3.Returns all pairs of numbers from both arrays such that the number from numbersA is less
            //than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 }
            //// int[] numbersB = { 1, 3, 5, 7, 8 };
            //string y = "is less than";
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new { a, y, b };
            //foreach (var x in result) { Console.WriteLine(x); }

            //        var result = numbersA
            //.SelectMany(a => numbersB
            //    .Where(b => a < b)
            //    .Select(b => new { a, y, b }));
            //        foreach (var item in result) { Console.WriteLine(item); } 
            #endregion

            #region EX020

            //4.Select all orders where the order total is less than 500.00
            ////var result = ProductList.Where(P=>P.UnitPrice<500);
            ////foreach (var item in result) { Console.WriteLine(item); }

            //var result = from p in ProductList
            //             where p.UnitPrice < 500
            //             select p;
            //foreach (var p in result) { Console.WriteLine(p); } 
            #endregion

            //LINQ - Set Operators

            #region EX021
            //1.Find the unique Category names from Product List
            //var result = ProductList.Select(P=>P.Category).Distinct();
            ////foreach (var item in result) { Console.WriteLine(item); }

            //var result = (from p in ProductList
            //              select p.Category).Distinct();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region EX022
            //2.Produce a Sequence containing the unique first letter from both product and customer names.

            //var productLetters = ProductList.Select(p => p.ProductName[0]);
            //var customerLetters = CustomerList.Select(p => p.CustomerName[0]);
            //var result = productLetters.Union(customerLetters).Distinct();
            //foreach (var x in result)
            //{
            //    Console.WriteLine(x);
            //}

            //var productLetters = from p in ProductList
            //                     select p.ProductName[0];

            //var customerLetters = from P in CustomerList
            //                      select P.CustomerName[0];

            //var result = productLetters
            //                .Union(customerLetters)
            //                .Distinct();

            //foreach (var x in result)
            //{
            //    Console.WriteLine(x);
            //} 
            #endregion

            #region EX023

            //            3.Create one sequence that contains the common first letter from both product and customer
            //names.
            //var productLetters = ProductList
            //                        .Select(p => p.ProductName[0]);
            //var customerLetters = CustomerList.Select(p => p.CustomerName[0]);
            //var result = productLetters.Intersect(customerLetters);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var productLetters = from p in ProductList
            //                     select p.ProductName[0];

            //var customerLetters = from P in CustomerList
            //                      select P.CustomerName[0];

            //var result = productLetters.Intersect(customerLetters);

            //foreach (var ITEM in result)
            //{
            //    Console.WriteLine(ITEM);
            //} 
            #endregion

            #region EX24
            //            4.Create one sequence that contains the first letters of product names that are not also first letters
            //of customer names

            //            var productLetters = ProductList.Select(p => p.ProductName[0]);
            //            var customerLetters = CustomerList.Select(P => P.CustomerName[0]);
            //            var result = productLetters.Except(customerLetters);
            //           foreach (var item in result)
            //            {
            //                Console.WriteLine(item);
            //            }

            //var productLetters = from p in ProductList
            //                     select p.ProductName[0];

            //var customerLetters = from P in CustomerList
            //                      select P.CustomerName[0];

            //var result = productLetters.Except(customerLetters);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            //LINQ - Partitioning Operators
            #region EX025

            //1.Get the first 3 orders from customers in Washington

            //var result = CustomerList.Where(P => P.City == "Washington").Take(3);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = (from c in CustomerList
            //              where c.City == "Washington"
            //              select c).Take(3);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region EX026

            //2.Get all but the first 2 orders from customers in Washington.

            //var result = CustomerList.Where(c => c.City == "Washington").Select(c => c.Orders).Skip(2);                           
            //foreach (var order in result)
            //{
            //    Console.WriteLine(order); 
            //}


            //var result = (from c in CustomerList
            //              where c.City == "Washington"
            //              from o in c.Orders   
            //              select o).Skip(2);   

            //foreach (var order in result)
            //{
            //    Console.WriteLine(order);
            //} 
            #endregion

            #region EX027
            //3.Return elements starting from the beginning of the array until a number is hit that is less than
            //its position in the array.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers
            //                .TakeWhile((num, index) => num >= index);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}

            //var result = (from item in numbers.Select((num, index) => new { num, index })
            //              where item.num >= item.index
            //              select item.num);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //} 
            #endregion

            #region EX028
            /*4.Get the elements of the array starting from the first element divisible by 3.
            //int [] numbers = {5, 4, 1, 3, 9, 8, 6, 7, 2, 0};*/
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile(p => p % 3 != 0);
            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //}

            //var result =
            //    from n in numbers
            //    where n >= numbers.First(x => x % 3 == 0)
            //    select n;

            //foreach (var number in result)
            //{
            //    Console.WriteLine(number);
            //} 
            #endregion

            /*LINQ - Quantifiers*/
            #region EX029
            //1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into
            //        ////Array of String First) contain the substring 'ei'.
            //        //string[] words = { "apple", "receive", "eight", "friend" };
            //        //bool hasEi = words.Any(word => word.Contains("ei"));
            //        //Console.WriteLine(hasEi );

            //        var result =from w in words
            //where w.Contains("ei")
            //select w;
            //        foreach (var w in result) { Console.WriteLine(w); } 
            #endregion

            #region EX030
            /*2. Return a grouped a list of products only for categories that have at least one product that is out
           of stock*/


            //        var result = ProductList .GroupBy(p => p.Category)
            //.Where(g => g.Any(prod => prod.UnitsInStock == 0))
            //.Select(g => new
            //{
            //    Category = g.Key,
            //    Products = g.ToList()
            //});

            //        foreach (var category in result)
            //        {
            //            Console.WriteLine($"Category: {category.Category}");
            //            foreach (var prod in category.Products)
            //            {
            //                Console.WriteLine($"   {prod.ProductName} (Stock: {prod.UnitsInStock})");
            //            }
        }


        //        var result =
        //from p in ProductList
        //group p by p.Category into g
        //where g.Any(prod => prod.UnitsInStock == 0)
        //select new
        //{
        //    Category = g.Key,
        //    Products = g.ToList()
        //};

        //        foreach (var category in result)
        //        {
        //            Console.WriteLine($"Category: {category.Category}");
        //            foreach (var prod in category.Products)
        //            {
        //                Console.WriteLine($"   {prod.ProductName} (Stock: {prod.UnitsInStock})");
        //            }
        //        } 
        #endregion

    }
    }
