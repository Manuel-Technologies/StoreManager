using System;

using System.Linq;

using System.Collections.Generic;



namespace HelloWorld;

public class storeManager
{

    static string[] itemList = { "rice", "beans", "yam", "palm oil", "fishes", "fresh tomatoes", "biscuits", "smoked fish", "maggi" };
    static int[] itemPrice = { 500, 100, 300, 1200, 3000, 4500, 3013, 2000, 1500 };
    static int[] cartIndexes = new int[10];
    static int[] cartQuantities = new int[10];

    static int itemQuantity;
    static int itemId;
    static int cartCount = 0;





    public static void Main()
    {


        Console.WriteLine("welcome to our store");
        Console.WriteLine("");
        Console.WriteLine("--------------------------");
        Console.WriteLine("");
        Console.WriteLine("these are the list of items available");
        Console.WriteLine("");

        ListItem();
        ChooseItem();
        ItemQuantity();


        while (true)
        {
            Console.WriteLine("do you still want to buy another another item ?  (yes or no)");
            string buyerResponse = Console.ReadLine();

            if (buyerResponse == "yes")
            {
                ListItem();
                ChooseItem();
                ItemQuantity();
            }

            else if (buyerResponse == "no")
            {
                // Console.WriteLine("choose 0 to check put");  
                break;
            }


        }

        CheckOut();




    }

    //FUNCTION FOR ITEM LIST   

    static void ListItem()
    {

        for (int i = 0; i < 9; i++)
        {
            Console.WriteLine($" {i + 1} {itemList[i]} : ₦{itemPrice[i]}");
        }


    }

    static void ChooseItem()

    {

        while (true)
        {


            Console.WriteLine("");
            Console.WriteLine("choose the item you want to buy");
            itemId = int.Parse(Console.ReadLine());
            int itemIndex = itemId - 1;




            if (itemId <= 9 && itemId >= 1)
            {

                Console.WriteLine($"you selected {itemList[itemIndex]} and the price is ₦{itemPrice[itemIndex]}");
            }


            else { Console.WriteLine("choose a valid item"); }

            break;

        }


    }


    static void ItemQuantity()
    {
        int itemIndex = itemId - 1;

        Console.WriteLine($"choose the quantity of {itemList[itemIndex]} that you want to buy ");
        itemQuantity = int.Parse(Console.ReadLine());
        int totalPrice = itemPrice[itemIndex] * itemQuantity;
        cartIndexes[cartCount] = itemIndex;
        cartQuantities[cartCount] = itemQuantity;
        cartCount++;



    }

    static void CheckOut()
    {
        Console.WriteLine("below are the things you purchased");
        Console.WriteLine("");

        int grandTotal = 0;


        for (int i = 0; i < cartCount; i++)
        {



            int itemIndex = cartIndexes[i];
            int quantity = cartQuantities[i];
            int itemTotal = itemPrice[itemIndex] * quantity;

            grandTotal += itemTotal;

            Console.WriteLine($"{itemList[itemIndex]} × {quantity} = {itemTotal}");






        }
        Console.WriteLine($"grand total = {grandTotal}");


    }

}

