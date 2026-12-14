/*სავარჯიშო №1 — კალკულატორი 

მარტივი 

შექმენით პროგრამა, რომელიც: 

მიიღებს მომხმარებლისგან ორ რიცხვს. 

შეკრებს ამ რიცხვებს. 

გამოაკლებს ერთმანეთს. 

გაამრავლებს ერთმანეთს. 

გაყოფს პირველ რიცხვს მეორეზე. 

დაბეჭდეთ ყველა შედეგი ეკრანზე. 
Enter first number: 10 

Enter second number: 5 

 

Addition: 15 

Subtraction: 5 

Multiplication: 50 

Division: 2 */

Console.Write("Enter first number:");
double firstNum = double.Parse(Console.ReadLine());

Console.Write("Enter second number:");
double secondNum = double.Parse(Console.ReadLine());

double sum = firstNum  + secondNum;
double sub = firstNum - secondNum;
double mult = secondNum * firstNum;
double div  = secondNum / firstNum;

Console.WriteLine($"Addition: {sum}");
Console.WriteLine($"Subtraction: {sub}");
Console.WriteLine($"Multiplication: {mult}");
Console.WriteLine($"Division: {div}");