using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using static SssionLINQ02.ListGenerator;
namespace SssionLINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ: 40 Extension method
            // LINQ: 13 Category
            #region 1. Filteration Operator
            //1.Filteration Operator --where/OfType
            //All Product Out Stock


            // //Fluent Syntax
            //var result= ProductList.Where(p=>p.UnitsInStock==0);



            ////Query Syntax[Query Exprssion]
            //var result =from P in ProductList
            //            where P.UnitsInStock == 0
            //            select P;


            //var result= ProductList.Where(P=>P.Category=="Meat/Poultry");
            //var result = from P in ProductList
            //             where P.Category == "Meat/Poultry"
            //             select P;


            //Index where Valid only in fluent syntax
            //Can't Be wrriten Using Query Syntax
            ////var result = ProductList.Where(P => P.UnitsInStock > 0 && P.Category == "Meat/Poultry");
            //var result = from P in ProductList
            //             where P.UnitsInStock > 0 && P.Category == "Meat/Poultry"
            //             select P;
            //var result=ProductList.Where((P, Index) => Index < 10 && P.UnitsInStock == 0);
            //var result=ProductList.Where((P, Index) => Index <5);
            //var result=ProductList.Where((P, Index) => Index <5 && P.UnitsInStock>0);
            //var result = ProductList.Where(P => P.UnitsInStock > 0).Where((P, I) => I < 5);

            //   ArrayList arrayList = new ArrayList() { 1, 2, 3, "Ahmed", "Ali", 1.3, 1.5, 1.3f, 1.8f, 2.5m, 4.5m, ProductList[0], ProductList[1] };
            //var result= arrayList.OfType<Product>();
            //   foreach (var item in result)
            //   {
            //       Console.WriteLine(item);
            //   } 
            #endregion

            #region 2. Transformation Operators-select/SelectMany
            //2. Transformation Operators-select/SelectMany

            //  Fluent sysntax 
            //var result=ProductList.Select(p=>p.ProductName);



            //var result=  from P in ProductList
            //             select P.ProductName;



            //var result = ProductList.Where(P => P.UnitsInStock > 0 && P.Category=="Seafood")
            //    .Select(P=>new {P.ProductName,
            //        P.Category,
            //        OldPrice=P.UnitPrice,
            //        NewPrice=P.UnitPrice-P.UnitPrice*.1m});

            //var result=from P in ProductList
            //           where P.UnitsInStock > 0 && P.Category == "Seafood"
            //           select new {
            //               P.ProductName,
            //               P.Category,
            //               OldPrice = P.UnitPrice,
            //               NewPrice = P.UnitPrice - P.UnitPrice * .1m
            //           };
            //var result=  CustomerList.Select(c => c.CustomerName);
            //var result=  CustomerList.SelectMany(c => c.Orders);


            //var result = from c in CustomerList
            //            from O in c.Orders
            //            select O;

            //Index select Valid only in Fluent Syntax
            //CAN'T Be wrriten Using Query Syntax
            //var result=ProductList.Select((P,I)=>new {I,P.ProductName}).Where(P=>P.I<5);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 3.Ordering Operator
            //3.Ordering Operator
            //sorting
            //var result = ProductList.OrderBy(P => P.UnitPrice).Select(P => new {P.ProductName,P.UnitPrice,P.UnitsInStock}  );
            //var result = ProductList.OrderBy(P => P.UnitsInStock)
            //    .Select(P => new 
            //    {P.ProductName,
            //        P.UnitPrice
            //        ,P.UnitsInStock}  );
            ////foreach (var item in result)
            ////{ Console.WriteLine(item); }
            //var result = ProductList.OrderByDescending(P => P.UnitsInStock)
            //    .Select(P => new 
            //    {P.ProductName,
            //        P.UnitPrice
            //        ,P.UnitsInStock}  );
            //foreach (var item in result)
            //{ Console.WriteLine(item); } 
            #endregion


            #region 4.Elemnts Operators 

            //4.Elemnts Operators -Immediate Execution 

            //ProductList = new List<Product>();

            ////var result= ProductList.First(); //May throw Exception [Sequence Contains No elements] 
            ////var result = ProductList.Last(); //May throw Exception [Sequence Contains No elements]
            ////var result = ProductList.First(P => P.UnitsInStock == 1000);//May throw Exception [Sequence Contains No elements]
            ////Console.WriteLine(result);
            ////var result = ProductList.Last(P => P.UnitsInStock == 1000);

            //var result = ProductList.FirstOrDefault(new Product { ProductName="Defult Product Name",});
            //Console.WriteLine(result);



            //var result=ProductList.ElementAt(0);//May throw Exception [Sequence Contains No elements]
            //var result = ProductList.ElementAtOrDefault(0);
            //Console.WriteLine(result);

            //var result = ProductList.Single();//May throw Exception [Sequence Contains No elements]
            ////Sequnce Contain more than one elemnt
            ////Sewunce Contain no elemnt


            //Console.WriteLine(result); 
            #endregion

            #region 5. Aggreegate Operators-Immediate Execution
            ////5. Aggreegate Operators-Immediate Execution
            //// Count-Sum-Max-Min-Avg
            ////var result = ProductList.Count();
            //var result = ProductList.Count;
            //Console.WriteLine(result);
            //var result = ProductList.Count(P=>P.UnitsInStock==0);//

            //var result=ProductList.Where(P=>P.UnitsInStock==0).Count();
            //Console.WriteLine(result);


            ////sum
            ////var result=ProductList.Sum(P=>P.UnitPrice);
            //var result = ProductList.Sum(P => P.UnitsInStock);
            //Console.WriteLine(result);

            //  //AVG   
            //var result=  ProductList.Average(P=>P.UnitPrice);
            //  Console.WriteLine(result);


            //////Max
            ////var result = ProductList.Max(new ProductComparerUnitInStock());
            ////Console.WriteLine(result);

            //var result=ProductList.Max(P=>P.UnitPrice);
            ////min
            //var result =  ProductList.Min(new ProductComparerUnitInStock()); 
            #endregion

            #region 7.Generation Operator
            //7.Generation Operator

            //the only way to call  this method as -->Class Member method throught "Enumerable"Class
            //Range,Empty,Repeat
            ////var result=   Enumerable.Range(1, 100);
            ////var result=   Enumerable.Empty<Product>().ToList();
            //var result = Enumerable.Repeat(ProductList[0], 3);
            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 8.Set Operator-Union Family
            ////8.Set Operator-Union Family
            //var seq01 = Enumerable.Range(1, 100);
            //var seq02 = Enumerable.Range(50, 100);
            //////var result=seq01.Union(seq02);  //Like Union In sql Without Duplication
            ////var result = seq01.Concat(seq02);//Like Union In sql With Duplication
            ////result = result.Distinct();                      //Remove Duplication
            //var result = seq01.Intersect(seq02);
            //foreach (var item in result)
            //{
            //    Console.Write($"{item}");
            //} 
            #endregion

            #region 9. Quantifiers Operators -Return Boolean
            //9. Quantifiers Operators -Return Boolean
            ////// Any-all-SequenceEquals-Contains 
            //var seq01 = Enumerable.Range(1, 100);
            //var seq02 = Enumerable.Range(50, 100);
            // //Any()-->Return True if there are at least ine element [in Sequence or match the condition ]
            // //var result=seq01.Any(N=>N %2==0);
            // //ProductList=new List<Product>();
            // var result = ProductList.Any(P=>P.UnitsInStock==0);
            // Console.WriteLine(result);


            //All()-->True if  All element  match the conditions Or sequence is empty
            //var result= ProductList.All(p=>p.UnitPrice>0);
            // Console.WriteLine(result);

            //SequenceEquals();

            //    var result=seq01.SequenceEqual(seq02);
            //Console.WriteLine(result);


            ////Contains()
            //var reult = seq01.Contains(1);

            //var result = ProductList.Contains(); 
            #endregion

            #region 10.Zipping Operators
            //10.Zipping Operators
            //zip
            //List<string> Words = new List<string>() { "Ten", "Twenty", "Thirty", "Fourty" };
            //List<int> Numbers = new List<int>() { 10, 20, 30, 40 };
            //var result = Words.Zip(Numbers, (W, N) => $"{N}-->{W}");
            //foreach (var items in result)
            //{
            //    Console.WriteLine(items);
            //}
            #endregion

            #region  //11.Grouping Operators
            //    //11.Grouping Operators
            //var result=  ProductList.GroupBy(P => P.Category);

            //var result = from p in ProductList
            //         where p.UnitsInStock > 0
            //         group p by p.Category
            //         into Category
            //         where  Category.Count()>10
            //         select new {CategoryName=Category.Key,CountOfCategory=Category.Count()};

            //foreach (var item in result) 
            //{
            //    Console.WriteLine(item);
            //}

            //var result = ProductList.Where(P => P.UnitsInStock > 0)
            //                      .GroupBy(P => P.Category)
            //                      .Where(P => P.Count() > 5)
            //                      .Select(g => new
            //                      {
            //                          CategoryName = g.Key,
            //                          CountOfCategory = g.Count()
            //                      });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            //foreach (var Category in result) 
            //{
            //    Console.WriteLine(Category.Key);
            //    foreach (var Product in Category)
            //    {
            //        Console.WriteLine($"......{Product}");
            //    }
            //} 
            #endregion


            #region 12.Partioning Operators-Take,TakeLast,Skip,SkipLast,TakeWhile,SkipWhile
            //12.Partioning Operators-Take,TakeLast,Skip,SkipLast,TakeWhile,SkipWhile
            //var result= ProductList.Where(P=>P.UnitsInStock==0).Take(2);
            //var result= ProductList.Where(P=>P.UnitsInStock==0).TakeLast(2);
            ////var result = ProductList.Skip(5).Take(5);
            ////var result = ProductList.SkipLast(5).Take(5);
            //foreach (var item in result) 
            //// {
            ////    Console.WriteLine(item);
            //// }
            ////     int[] Numbers = { 9,6,3,12,4,5};
            ////var result= Numbers.TakeWhile(N => N % 3 == 0);


            //int[] Numbers = { 9, 6, 3, 12, 4, 5 };
            //var result = Numbers.SkipWhile(N => N % 3 == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion


            #region 13.Let /Into
            //13.Let /Into
            //Query Syntax
            // aeoiuAEOIU

            //List<string> Names = new List<string>() { "Ahmed","Ali","Mohamed","Mona","Aya","Marim","Tuqqa","Sally","Mahmoud","Osama"};
            // var result= from Name in Names
            //             select Regex.Replace(Name, "[aeoiuAEOIU]",string.Empty)
            //             into NovouleNames
            //             where NovouleNames.Length > 3
            //             select NovouleNames;
            // foreach (var name in result) { Console.WriteLine(name); }

            //List<string> Names = new List<string>() { "Ahmed", "Ali", "Mohamed", "Mona", "Aya", "Marim", "Tuqqa", "Sally", "Mahmoud", "Osama" };
            //var result = from Name in Names
            //            let NovouleNames= Regex.Replace(Name, "[aeoiuAEOIU]", string.Empty)
            //             where NovouleNames.Length > 3
            //             select NovouleNames;
            //foreach (var name in result) { Console.WriteLine(name); }
            //var result=  Regex.Replace("Ahmed", "[aeoiuAEOIU]", string.Empty);
            //  Console.WriteLine(result); 
            #endregion
        }
    }
}
