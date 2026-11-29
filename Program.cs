
using LINQ.DataSources;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var ProductNameWithIndex = Source.ProductList
            //    .Select((x, i) => $"{i+1}, {x.ProductName}");
            //foreach(var item in ProductNameWithIndex)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q2
            //var Sort = Source.ProductList
            //    .OrderBy(n => n.Category)
            //    .ThenBy(x => x.UnitPrice);
            //foreach(var item in Sort)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q3
            //var product = Source.ProductList
            //    .Where(x => x.Category == "Beverages")
            //    .OrderByDescending(n => n.UnitsInStock)
            //    .Select(x => new { x.ProductName, x.UnitsInStock});
            //foreach(var item in product)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4
            //var ProductNum = Source.ProductList
            //    .Select((x, i) => $"{i + 1} , {x.ProductName}");
            //foreach(var item in ProductNum)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q5
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var array = Arr
                .OrderBy(x=>x.Count())
                .ThenBy(x => x, StringComparer.OrdinalIgnoreCase) ;

            foreach(var item in array)
            {
                Console.WriteLine(item);
            }
            #endregion



        }
    }
}
