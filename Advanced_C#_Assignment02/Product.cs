using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C__Assignment02
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; }

        public static List<Product> SearchProductsc(List<Product> products, Func<Product, bool> func ) 
        {
            List<Product> resault = [];
            foreach (Product product in products)
            {
                if(func(product))
                    resault.Add(product);
            }
            return resault;
        }

        public static void PrintReport(List<Product> products,Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        public static List<string> TransformProducts(List<Product> products, Func<Product,string> func)
        {
            List<String> resault = [];
            foreach (Product product in products)
            {
                    resault.Add( func(product) );
            }
            return resault;
        }
        public static List<Product> FilterProducts(List<Product> products,Predicate<Product> predicate)
        {
            List<Product> resault = [];
            foreach (Product product in products)
            {
                if (predicate(product))
                {
                    resault.Add(product);
                }
            }
            return resault;
        }
        
    }
}
