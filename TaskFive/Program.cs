/*შექმენით პროგრამა, რომელიც მიიღებს სტუდენტის ქულას 0-დან 100-მდე. 
განსაზღვრეთ შეფასება შემდეგი წესებით: 
ქულა
შეფასება
90 - 100 
A 

80-89 
B 

70-79 
C 

50-69 
D 

0-49 
F 

თუ მომხმარებელმა შეიყვანა 0-ზე ნაკლები ან 100-ზე მეტი რიცხვი, დაბეჭდეთ Invalid score. 

გამოიყენეთ: if-else if-else, შედარების ოპერატორები. */

int score = default(int);

score = -5;

if (score >= 90 &&  score <= 100)
{
    Console.WriteLine("A");
}
else if (score >= 80 && score < 90)
{
    Console.WriteLine("B");
}
else if(score >= 70 && score < 80)
{
    Console.WriteLine("C");
}
else if (score >= 50  && score < 70)
{
    Console.WriteLine("D");
}
else if (score >= 0 && score < 50)
{
    Console.WriteLine("f");
}
else
{
    Console.WriteLine("Invalid score.");
}