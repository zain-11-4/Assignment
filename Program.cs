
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
            var Sort = Source.ProductList
                .OrderBy(n => n.Category)
                .ThenBy(x => x.UnitPrice);
            foreach(var item in Sort)
            {
                Console.WriteLine(item);
            }

            #endregion
        }
    }
}
