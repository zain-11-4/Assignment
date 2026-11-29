
using LINQ.DataSources;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            var ProductNameWithIndex = Source.ProductList
                .Select((x, i) => $"{i+1}, {x.ProductName}");
            foreach(var item in ProductNameWithIndex)
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
