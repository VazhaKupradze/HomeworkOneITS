/*მომხმარებელმა უნდა შეიყვანოს სამი რიცხვი. 
პროგრამამ უნდა განსაზღვროს, რომელი რიცხვია ყველაზე დიდი და დაბეჭდოს მისი მნიშვნელობა. 
გამოიყენეთ: if-else if-else, >.
მაგალითი

Enter first number: 15

Enter second number: 30

Enter third number: 20

Largest number: 30 */


Console.Write("Enter first number: ");

int numOne = int.Parse(Console.ReadLine());

Console.Write("Enter second number: ");

int numTwo = int.Parse(Console.ReadLine());

Console.Write("Enter third number: ");

int numThree = int.Parse(Console.ReadLine());

if (numOne > numTwo && numOne > numThree)
{
    Console.WriteLine($"Largest number: {numOne}");
}
else if (numTwo > numOne && numTwo > numThree)
{
    Console.WriteLine($"Largest number: {numTwo}");
}
else if (numThree > numTwo && numThree > numOne)
{
    Console.WriteLine($"Largest number: {numThree}");
}
else
{
    Console.WriteLine("Error!");
}