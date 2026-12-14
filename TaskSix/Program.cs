/*წარმოიდგინეთ, რომ გაქვთ ონლაინ მაღაზია. 
მომხმარებელმა უნდა შეიყვანოს: 
პროდუქტის ფასი. 
არის თუ არა VIP მომხმარებელი (true ან false). 
ფასდაკლების წესები: 
თუ მომხმარებელი VIP - ია, მიიღოს 20 % -იანი ფასდაკლება. 
თუ VIP არ არის, მაგრამ პროდუქტის ფასი 100 ლარზე მეტია, მიიღოს 10 % -იანი ფასდაკლება. 
სხვა შემთხვევაში ფასდაკლება არ ეკუთვნის. 
დაბეჭდეთ საბოლოო გადასახდელი თანხა. 
გამოიყენეთ: if-else if-else, && ან შესაბამისი ლოგიკა, არითმეტიკული ოპერატორები. 
მაგალითი 

Product price: 200

Is VIP: false


Discount: 10 %

Final price: 180 GEL */

Console.Write("Enter product price: ");

double productPrice = double.Parse(Console.ReadLine());

Console.Write("Enter 'Y' if you are VIP: ");

bool statusCheck  = default ;

string statusChecker = Console.ReadLine();

if (statusChecker == "Y" || statusChecker == "y")
{
    statusCheck = true ;
}
else
{
    statusCheck = false ;
}

if(statusCheck == true)
{
    Console.WriteLine("You are VIP");
    Console.WriteLine("Discount 20%");
    Console.WriteLine($"Final Price: {productPrice - (productPrice * 20 / 100)}");
}
else if (statusCheck == false && productPrice >= 100)
{
    Console.WriteLine("You are not VIP");
    Console.WriteLine("Product price more than 100");
    Console.WriteLine("Discount 10%");
    Console.WriteLine($"Final Price: {productPrice - (productPrice * 10 /100)}");
}
else
{
    Console.WriteLine("You are not VIP");
    Console.WriteLine("Product price less than 100");    
    Console.WriteLine("No Discount");
    Console.WriteLine($"Final Price: {productPrice}");
}