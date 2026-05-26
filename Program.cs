using System.Collections;
using System.Numerics;

namespace SimpleProductManagement_CourseraProject1
{
    //Inventory management system
    //To complete this challenge, you will need to create a console application where users can manage product stock. Users should be able to add new products, update stock, and remove products.
    //Some key features include:
    //    Add new products with name, price, and stock quantity.
    //    Update stock when products are sold or restocked.
    //    View all products and their stock levels.
    //    Remove products from inventory.

    /* 
     Steps:
    1. Define what a product is:
        - Product is object which has certain attributes, in our circumstances they are:
            * Name;
            * Price
            * Quantity status
    2. Define what application should do:
        - That application should be able to:
            * Add products 
            * Update products quantity
            * Remove products
            * List all products with their names, price and current status
     */
    public static class Program
    {
        static void Main(string[] args)
        {
            string product1 = "Chocolate";
            double price1 = 58.44;
            int quantity = 5;

            string product2 = "Chocolate2";
            double price2 = 58.85;
            int quantity2 = 2;

            Product product = new Product(product1, price1, quantity);
            Product product22 = new Product(product2, price2, quantity2);

            List<Product> productsList = new List<Product>();

            productsList.Add(product);
            productsList.Add(product22);
            

            string imeProizvoda = "Chocolate";
            
            

            ProgramMethods.DeleteProduct(productsList);

        }
        public class Product
        {
            public string Name { get; set; }
            public double Price { get; set; }
            public int Quantity { get; set; }

            public Product(string nameOfProduct, double priceOfProduct, int quantityOfProduct)
            {
                Name = nameOfProduct;
                Price = priceOfProduct;
                Quantity = quantityOfProduct;
            }
        }
        public static class ProgramMethods
        {
            public static void ShowAllProductsInStock(List<Product> listOfProducts)
            {
                foreach (var item in listOfProducts)
                {
                    Console.WriteLine(item.Name + " " + item.Price + " " + item.Quantity);
                }
            }

            public static void DeleteProduct(List<Product> listOfproducts)
            {
                string? nameOfProduct = string.Empty;
                while (nameOfProduct == string.Empty)
                {
                    Console.WriteLine("Insert product name which you want to delete: ");
                    nameOfProduct = Console.ReadLine();
                    for (int i = 0; i < listOfproducts.Count; i++)
                    {
                        string productName = listOfproducts[i].Name.ToString();
                        if (nameOfProduct == productName)
                        {
                            listOfproducts.Remove(listOfproducts[i]);
                        }
                        else
                        {
                            Console.WriteLine($"Product: {nameOfProduct} not exists.");
                            nameOfProduct = string.Empty;
                        }
                    }
                }

            }
        }
    }
}
