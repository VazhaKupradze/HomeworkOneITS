/*რთული
წარმოიდგინეთ, რომ ქმნით მარტივ საბანკო პროგრამას. 
მომხმარებლის ანგარიშზე თავდაპირველად არის 1000 ლარი. 
პროგრამამ მომხმარებელს უნდა შესთავაზოს სამი მოქმედება: 
ბალანსის ნახვა. 
თანხის შეტანა. 
თანხის გამოტანა. 
მოთხოვნები:
ბალანსის ნახვისას დაბეჭდეთ არსებული თანხა. 
თანხის შეტანისას გაზარდეთ ბალანსი. 
თანხის გამოტანისას შეამოწმეთ, აქვს თუ არა მომხმარებელს საკმარისი თანხა. 
თუ თანხა არასაკმარისია, დაბეჭდეთ Insufficient balance. 
თუ მომხმარებელი შეიყვანს არასწორ მოქმედებას, დაბეჭდეთ Invalid operation. 
გამოიყენეთ: switch, if-else, +=, -=, >=.
მაგალითი

1.Check balance
2. Deposit 
3. Withdraw 

Choose operation: 2

Enter amount: 500
New balance: 1500 GEL
 */
double balance = 1000;

Console.WriteLine("Check Balance - Press 1");

Console.WriteLine("Deposit Balance - Press 2");

Console.WriteLine("Withdraw Balance - Press 3");

Console.WriteLine("Cancel Operation - Press 4");


int opNumber = int.Parse(Console.ReadLine());


if  (opNumber == 1)
{
    Console.WriteLine($"Balance: {balance}");
}
else if (opNumber == 2)
{
    Console.WriteLine("Enter amount: ");
    double deposit = double.Parse(Console.ReadLine());

    double depositBalance = balance + deposit;

    Console.WriteLine($"New balance: {depositBalance}");
}
else if (opNumber == 3)
{
    Console.WriteLine("Enter withdraw: ");
    double withdraw = double.Parse(Console.ReadLine());

    double withdrawBalance = balance - withdraw;
    
    if (withdrawBalance < 0)
    {
        Console.WriteLine("Insufficient funds.");
        return;
    }

    Console.WriteLine($"New Balance: {withdrawBalance}");
}
else if (opNumber == 3)
{
    return;
}
else
{
    Console.WriteLine("Wrong Command!");
}