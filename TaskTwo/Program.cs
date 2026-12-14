/*
შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს ერთ მთელ რიცხვს და შეამოწმებს, არის თუ არა ის ლუწი ან კენტი. 
თუ რიცხვი ლუწია, დაბეჭდეთ Even. 
თუ კენტია, დაბეჭდეთ Odd. 
გამოიყენეთ: %, if-else, ==.
მაგალითი

Enter number: 7

Result: Odd */

Console.Write("Enter number:");

int number = int.Parse(Console.ReadLine());

if  (number % 2 == 0)
{
    Console.WriteLine($"Result: {number} is Even number");
}
else
{
    Console.WriteLine($"Result: {number} is Odd number");
}