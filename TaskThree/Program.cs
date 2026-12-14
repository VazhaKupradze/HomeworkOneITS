//შექმენით პროგრამა, რომელიც მომხმარებელს შეეკითხება ასაკს. 
//თუ ასაკი 18 ან მეტია, დაბეჭდეთ You are an adult. 
//სხვა შემთხვევაში დაბეჭდეთ You are a minor. 
//გამოიყენეთ: if-else, >=.
//მაგალითი

//Enter your age: 16

//You are a minor 

Console.Write("Enter your age: ");

int age = int.Parse(Console.ReadLine());

if (age >= 18)
{
    Console.WriteLine("You are an adult");
}
else
{
    Console.WriteLine("You are a minor");
}