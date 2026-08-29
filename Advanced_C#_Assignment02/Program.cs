using System.Collections;
using System.Xml.Linq;

namespace Advanced_C__Assignment02
{
    internal class Program
    {
        static void Main()
        {
            List<Product> catalog = new()
            {
                new Product {Id= 1, Name= "Laptop"      ,Category= "Electronics",Price= 1200,Stock= 10 },
                new Product {Id= 2, Name= "Phone"       ,Category= "Electronics",Price= 800 ,Stock= 25 },
                new Product {Id= 3, Name= "T-Shirt"     ,Category= "Clothing"   ,Price= 30  ,Stock= 100},
                new Product {Id= 4, Name= "Jeans"       ,Category= "Clothing"   ,Price= 60  ,Stock= 50 },
                new Product {Id= 5, Name= "Chocolate"   ,Category= "Food"       ,Price= 5   ,Stock= 200},
                new Product {Id= 6, Name= "Coffee Beans",Category= "Food"       ,Price= 15  ,Stock= 80 },
                new Product {Id= 7, Name= "C# Book"     ,Category= "Books"      ,Price= 45  ,Stock= 30 },
                new Product {Id= 8, Name= "Novel"       ,Category= "Books"      ,Price= 20  ,Stock= 60 },
                new Product {Id= 9, Name= "Headphones"  ,Category= "Electronics",Price= 150 ,Stock= 40 },
                new Product {Id= 10,Name= "Jacket"      ,Category= "Clothing"   ,Price= 120 ,Stock= 15 }
            };




            List<Product> Electronicsproducts=Product.SearchProductsc(catalog, product => product.Category== "Electronics");
            Console.WriteLine("\n--- Electronics ---");
            foreach (Product x in Electronicsproducts)
            {
                Console.WriteLine($"{x.Name} ${x.Price} (Stock: {x.Stock})");
            }

            

            List<Product> under50Products = Product.SearchProductsc(catalog, product => product.Price < 50);
            Console.WriteLine("\n--- under 50 ---");
            foreach (Product x in under50Products)
            {
                Console.WriteLine($"{x.Name} ${x.Price} (Stock: {x.Stock})");
            }



            List<Product > inStockProducts = Product.SearchProductsc(catalog, product => product.Stock > 0);
            Console.WriteLine("\n--- In Stock ---");
            foreach (Product x in inStockProducts)
            {
                Console.WriteLine($"{x.Name} ${x.Price} (Stock: {x.Stock})");
            }




            List<Product> ClothingProductsUnder100 = Product.SearchProductsc(catalog, product => product.Price < 100 && product.Category == "Clothing");
            Console.WriteLine("\n--- Clothing products under 100 ---");
            foreach (Product x in ClothingProductsUnder100)
            {
                Console.WriteLine($"{x.Name} ${x.Price} (Stock: {x.Stock})");
            }





            Console.WriteLine("\n--- Short Report ---");
            Product.PrintReport(catalog, product => Console.WriteLine($"{product.Name} - ${product.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            Product.PrintReport(catalog, product => Console.WriteLine($"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"));

            Console.WriteLine("\nSummary List:");
            List<string> productText1 =Product.TransformProducts(catalog, product => { return $"{product.Name} (${product.Price})"; });
            foreach (string x in productText1)
            {
                Console.WriteLine(x);
            }

            Console.WriteLine("\nPrice Label:");
            List<string> productText2 =Product.TransformProducts(catalog, product => { return $"{product.Name} : {(product.Price>100? "Expensive!": "Affordable")}"; });
            foreach (string x in productText2)
            {
                Console.WriteLine(x);
            }


            Console.WriteLine("\n");
            List<Product> productsAlart =Product.FilterProducts(catalog, product => product.Stock < 20);
            foreach (Product x in productsAlart)
            {
                Console.WriteLine($"[LOW STOCK] {x.Name}: only {x.Stock} left!");
            }
        }
    }
}
