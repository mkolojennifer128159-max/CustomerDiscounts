using System;

class Program
{
    static void Main()
    {
        double billAmount, discount = 0, finalAmount;
        string category;

        Console.WriteLine("Enter customer category (senior / regular / industrial): ");
        category = Console.ReadLine().ToLower();

        Console.WriteLine("Enter bill amount: ");
        billAmount = Convert.ToDouble(Console.ReadLine());

        if (category == "senior")
        {
            discount = 0.20;
        }
        else if (category == "regular")
        {
            discount = 0.10;
        }
        else if (category == "industrial")
        {
            discount = 0.15;
        }
        else
        {
            discount = 0;
        }

        finalAmount = billAmount - (billAmount * discount);

        Console.WriteLine("Original Bill: " + billAmount);
        Console.WriteLine("Discount: " + (discount * 100) + "%");
        Console.WriteLine("Final Bill Amount: " + finalAmount);

        Console.ReadLine();
    }
}
