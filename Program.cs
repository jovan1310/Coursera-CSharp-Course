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
            * List all products with their names, price and quantity
     */
    public static class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>();
            ProgramMethods.ApplicationInterface(products);
            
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
                    Console.WriteLine("Name of product: " + item.Name + " ; " + "Price of product: " + item.Price + " ; " + "Quantity of product: "+ item.Quantity);
                }
            }

            public static void DeleteProduct(List<Product> listOfproducts)
            {
                string? nameOfProduct = string.Empty;
                bool productExists = false;
                while (nameOfProduct == string.Empty)
                {
                    Console.WriteLine("Insert product name which you want to delete: ");
                    nameOfProduct = Console.ReadLine();
                    for (int i = 0; i < listOfproducts.Count; i++)
                    {
                        string productName = listOfproducts[i].Name.ToString();
                        if (nameOfProduct == productName)
                        {
                            productExists = true;
                            listOfproducts.Remove(listOfproducts[i]);
                            Console.WriteLine($"Product - {nameOfProduct} has been deleted.");
                        }
                    }
                    if (productExists == false)
                    {
                        nameOfProduct = string.Empty;
                        Console.WriteLine("This product not exists, please try again");
                    }
                }
            }
            public static void AddProducts(List<Product> listOfProducts) 
            {
                string? nameOfProduct = string.Empty;
                double priceOfProduct = double.MinValue;
                int quantityOfProduct = int.MinValue;

                while (nameOfProduct == string.Empty)
                {
                    Console.WriteLine("Insert name of the product: ");
                    nameOfProduct = Console.ReadLine();
                    if (nameOfProduct == null)
                    {
                        Console.WriteLine("You haven't inserted anything, please try again \n");
                    }
                }

                while (priceOfProduct == double.MinValue)
                {
                    Console.WriteLine("Insert price of the product: ");
                    var userInput = Console.ReadLine();
                    if (double.TryParse(userInput, out double price))
                    {
                        priceOfProduct = price;
                    }
                    else
                    {
                        priceOfProduct = double.MinValue;
                        Console.WriteLine("Please insert a number as price of the product.");
                    }
                }
                while (quantityOfProduct == int.MinValue)
                {
                    Console.WriteLine("Insert quantity of product: ");
                    var userInput = Console.ReadLine();

                    if(double.TryParse(userInput, out double quantity))
                    {
                        quantityOfProduct = (int)quantity;
                    }
                    else
                    {
                        priceOfProduct = double.MinValue;
                        Console.WriteLine("Please insert a number as quantity of the product.");
                    }     
                }
            
            Product newProduct = new Product(nameOfProduct, (double)priceOfProduct, (int)quantityOfProduct);
            listOfProducts.Add(newProduct);
            }
        
            public static void UpdateQuantity(List<Product> listOfProducts)
            {

                string? nameOfProduct = string.Empty;
                double quantityOfProduct = double.MinValue;
                int quantity;
                bool productExists = false;

                while (nameOfProduct == string.Empty && quantityOfProduct == double.MinValue || productExists == false)
                {
                    Console.WriteLine("Insert name of the product: ");
                    nameOfProduct = Console.ReadLine();

                    Console.WriteLine("Insert the quantity of product: ");
                    double.TryParse(Console.ReadLine(), out quantityOfProduct);
                    quantity = (int)quantityOfProduct;

                    for (int i = 0; i < listOfProducts.Count; i++)
                    {
                        if (listOfProducts[i].Name == nameOfProduct)
                        {
                            productExists = true;
                            listOfProducts[i].Quantity = quantity;
                        }
                    }
                    if (productExists == false)
                    {
                        Console.WriteLine("This product not exist, please try again.");
                    }
                }
                
            }
        
            public static void ApplicationInterface(List<Product> listOfProducts)
            {
                int exitApplication = 6;
                double userInput = int.MinValue;

                while (userInput != exitApplication)
                {

                    MainMenu();

                    double.TryParse(Console.ReadLine(), out userInput);
                    userInput = (int)userInput;

                    switch (userInput)
                    {
                        case 1:
                            ShowAllProductsInStock(listOfProducts);
                            break;
                        case 2:
                            AddProducts(listOfProducts);
                            break;
                        case 3:
                            UpdateQuantity(listOfProducts);
                            break;
                        case 4:
                            DeleteProduct(listOfProducts);
                            break;
                        case 6:
                            break;
                        default:
                            userInput = 5;
                            break;
                    }

                }
            }
            
            public static void MainMenu()
            {
                Console.WriteLine("Choose option by inserting number: ");
                Console.WriteLine("Show all products: 1");
                Console.WriteLine("Add product: 2");
                Console.WriteLine("To update quantity for certain product: 3");
                Console.WriteLine("To delete certain product: 4");
                Console.WriteLine("To show main menu: 5");
                Console.WriteLine("To exit from this application: 6");
            }
        
        }
    }
}
