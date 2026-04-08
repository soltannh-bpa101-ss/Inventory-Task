using ConsoleApp8;
Inventory<Product> productInventory = new Inventory<Product>();
Product a1 = new Product("msi", 5000);
Product a2 = new Product("dell", 3020);
Product a3 = new Product("hp", 1501);
productInventory.AddItem(a1);
productInventory.AddItem(a2);
productInventory.AddItem(a3);

Console.WriteLine("\nmehsullar: ---------------");
productInventory.GetAllItems();

Console.WriteLine("\ndell i silirik: -----------");
productInventory.RemoveItem(a2);

Console.WriteLine("\nmehsullar: --------------");
productInventory.GetAllItems();

Console.WriteLine("\n1ci mehsulu axtaririq: --------------");
Product foundProduct = productInventory.FindByIndex(0);
if (foundProduct != null)
{
    Console.WriteLine("mehsul: " + foundProduct.ToString());
}
Console.WriteLine("\nbele bir index yoxdu:");
Product errorProduct = productInventory.FindByIndex(5);




Console.WriteLine("\nUsers");
Inventory<User> userInventory = new Inventory<User>();
User u1 = new User("EHMED", 25);
User u2 = new User("Tayfun", 22);
User u3 = new User("Qanyotcu", 28);
userInventory.AddItem(u1);
userInventory.AddItem(u2);
userInventory.AddItem(u3);

Console.WriteLine("\nUsers:--------------");
userInventory.GetAllItems();
Console.WriteLine("\n1ci useri axtaririq:");
User foundUser = userInventory.FindByIndex(0);
if (foundUser != null)
{
    Console.WriteLine($"user  {foundUser.ToString()}");
}