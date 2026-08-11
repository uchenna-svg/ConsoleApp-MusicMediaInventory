using System;


////input: name of user (string), name of the business(string)

//String userName, businessName;
//Console.WriteLine("Welcome to Meche Music store!!,\nYour inventory management system!");

//Console.Write("What is your name:");
//userName = Console.ReadLine();
//Console.Write(userName);

////getting input for name and business name 
//Console.Write("Whats your businessName:"); 
//businessName = Console.ReadLine();
//Console.Write(businessName);

///*
//    get product name , product in stock, total value of product\
////total value of product = no in stock *value of each product

//prodvalue =10.5
//prodcount = 5
//total value = 52.5
//*/
//string productName;
//float productValue;
//int productCount;
////get product name
//Console.WriteLine("What is your product name");

//String userName,businessName;
//int age;
//float first_million, price;

//Console.WriteLine("Welcome to Stream!!! \nYour hardware inventory");

//Console.WriteLine("What is your name");
//userName = Console.ReadLine();

//Console.WriteLine("What is your business name:");
//businessName = Console.ReadLine();

//businessName = "Stream";

//Console.WriteLine($"{userName},you are welcome to {businessName}");

//Console.WriteLine("What is your Age?");
//age = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("How much was your first million made");
//first_million = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("What is the price of your product");
//price = Convert.ToInt32(Console.ReadLine());

//String name, gender;
//Console.WriteLine("What is your name?:");
//name = Console.ReadLine();

////male or female
//Console.WriteLine("What is your gender?:");
//gender = Console.ReadLine();

//if (gender == "male")
//{
//    Console.WriteLine($"hello {name} you are a man");
//}
//else if (gender == "female")
//{
//    Console.WriteLine($"hello {name} you are a woman");
//}
//else {
//    Console.WriteLine($"hello {name} you are an lgbtq+");
//}


//int num1 = 10, num2 = 5;
//string input;
//int sum = num1 + num2; ;
//int quotient = num1 / num2;
//int product = num1 * num2;
//int diff = num1 - num2;

//Console.WriteLine("what is your operation?:");
////input = Convert.ToString(Convert.ToInt32(Console.Read()));
//input = Console.ReadLine();
//Console.WriteLine(input);
//if (input == "+")
//{
//    Console.WriteLine($"your sum is {sum}");
//}
//else if (input == "-")
//{
//    Console.WriteLine($"your diff is {diff}");
//}
//else if (input == "*")
//{
//    Console.WriteLine($"your product is {product}");
//}
//else if (input == "/")
//{
//    Console.WriteLine($"your quotient is {quotient}");


    // ---------- Session 1: Welcome banner, store setup ----------
    Console.WriteLine("====================================");
Console.WriteLine("      WELCOME TO MOVIE STORE       ");
Console.WriteLine("====================================");

Console.Write("Enter your Store Name: ");
string storeName = Console.ReadLine();

Console.Write("Enter the Owner Name: ");
string ownerName = Console.ReadLine();

Console.WriteLine($"\nWelcome, {ownerName}! Setting up {storeName}...");
Console.WriteLine("------------------------------------------\n");

// ---------- Movie inventory (parallel arrays) ----------
string[] titles = { "The Matrix", "Inception", "Interstellar", "Frozen", "Toy Story" };
double[] prices = { 4.99, 5.99, 6.49, 3.99, 3.49 };
int[] stock = { 10, 4, 7, 2, 15 };

Console.WriteLine("--- Movies In Stock ---");
for (int i = 0; i < titles.Length; i++)
{
    Console.WriteLine($"{i + 1}. {titles[i],-15} ${prices[i]:F2}   Qty: {stock[i]}");
}
Console.WriteLine();

// ---------- Session 2: Operators & expressions (process a sale) ----------
Console.WriteLine("--- Process a Sale ---");
Console.Write("Enter the number of the movie you want to buy: ");
int choice = Convert.ToInt32(Console.ReadLine()) - 1;

Console.Write("Enter quantity: ");
int quantity = Convert.ToInt32(Console.ReadLine());

double price = prices[choice];
double totalPrice = price * quantity;
Console.WriteLine($"Subtotal: ${totalPrice:F2}");

// Applying a flat discount if the order totals $5 or more
double flatDiscount = 2.00;
if (totalPrice >= 5.00)
{
    totalPrice -= flatDiscount;
    Console.WriteLine($"Applied ${flatDiscount:F2} discount for orders $5 or more");
}

Console.WriteLine($"Final Total: ${totalPrice:F2}\n");

// ---------- Session 3: Conditionals (stock check + purchase logic) ----------
if (quantity > stock[choice])
{
    Console.WriteLine($"Sorry, only {stock[choice]} copies of \"{titles[choice]}\" left. Purchase cancelled.\n");
}
else
{
    stock[choice] -= quantity;
    Console.WriteLine($"You bought {quantity} copy(ies) of \"{titles[choice]}\".");

    if (stock[choice] < 5)
    {
        Console.WriteLine($"Note: \"{titles[choice]}\" is now LOW STOCK ({stock[choice]} left).");
    }
    else
    {
        Console.WriteLine($"\"{titles[choice]}\" stock is OK ({stock[choice]} left).");
    }
}

Console.WriteLine($"\nThank you for shopping at {storeName}!");