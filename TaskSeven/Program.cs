/*შექმენით მარტივი ავტორიზაციის პროგრამა. 
წინასწარ განსაზღვრეთ: 
Username: admin
Password: 12345
მომხმარებელმა უნდა შეიყვანოს სახელი და პაროლი. 
თუ ორივე სწორია, დაბეჭდეთ Login successful. 
თუ რომელიმე არასწორია, დაბეჭდეთ Invalid username or password. 
გამოიყენეთ: if-else, &&, ==.
მაგალითი
Username: admin

Password: 12345

Login successful */

string userName = "admin";
string password = "12345";

Console.Write("Username: ");
string loginUserName = Console.ReadLine();

Console.WriteLine("Password: ");
string loginPassword  = Console.ReadLine();

if  (loginUserName == userName && loginPassword == password)
{
    Console.WriteLine("Login succssful.");
}
else
{
    Console.WriteLine("Invalid username or password.");
}