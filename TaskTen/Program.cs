/*შექმენით კინოთეატრის ბილეთების ფასის გამოთვლის პროგრამა. 
მომხმარებელმა უნდა შეიყვანოს: 
ასაკი.
არის თუ არა სტუდენტი (true ან false). 
ფილმის საწყისი ფასი — 20 ლარი. 
ფასდაკლების წესები: 
0 - დან 6 წლამდე — ბილეთი უფასოა. 
7-დან 17 წლამდე — 50%-იანი ფასდაკლება. 
18 წლის ან მეტი ასაკის სტუდენტი — 20%-იანი ფასდაკლება. 
დანარჩენ შემთხვევებში — სრული ფასი. 
დამატებითი მოთხოვნები: 
ასაკი არ უნდა იყოს უარყოფითი. 
არასწორი ასაკის შემთხვევაში დაბეჭდეთ Invalid age. 
საბოლოოდ დაბეჭდეთ გადასახდელი თანხა. 
გამოიყენეთ: if-else if-else, &&, შედარების ოპერატორები, არითმეტიკული ოპერატორები. 
მაგალითი 
Enter age: 20
Are you a student? true 

Ticket price: 20 GEL
Discount: 20 %
Final price: 16 GEL */

double ticketPrice = 20;

Console.WriteLine("Enter Your Age: ");
int age = int.Parse(Console.ReadLine());

if (age < 0)
{
    Console.WriteLine("Invalid Age.");
    return;
}
else if (age >= 0 && age <= 6)
{
    Console.WriteLine("Ticket price: 0 Gel");
    return;
}
else if (age >= 7 && age <= 17)
{
    Console.WriteLine("Ticket price: 20 Gel");
    Console.WriteLine("Discount: 50%");
    Console.WriteLine($"Final price: {ticketPrice - (ticketPrice * 50 / 100)}");
    return;
}

Console.WriteLine("Student status: ");
Console.WriteLine("Active - 1");
Console.WriteLine("Inactive - 2");

int opNumber = int.Parse(Console.ReadLine());
if (opNumber != 1 && opNumber != 2)
{
    Console.WriteLine("Invalid Command");
}

if (age >= 18 && opNumber == 1)
{
    Console.WriteLine("Ticket price: 20 Gel");
    Console.WriteLine("Discount: 20%");
    Console.WriteLine($"Final price: {ticketPrice - (ticketPrice * 20 / 100)}");
}
else if (age > 18 && opNumber == 2)
{
    Console.WriteLine("Ticket price: 20 Gel");
    Console.WriteLine($"Final price: {ticketPrice}");
}
else
{
    Console.WriteLine("Error!");
}