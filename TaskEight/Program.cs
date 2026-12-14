/*საშუალო
შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს რიცხვს 1-დან 7-მდე. 
პროგრამამ switch კონსტრუქციის გამოყენებით უნდა დაბეჭდოს შესაბამისი კვირის დღე. 
რიცხვი 
დღე 
1 
Monday 
2 
Tuesday 
3 
Wednesday 
4 
Thursday 
5 
Friday 
6 
Saturday 
7 
Sunday 
სხვა ნებისმიერი რიცხვის შემთხვევაში დაბეჭდეთ Invalid day. 
გამოიყენეთ: switch, case, break, default. */

int day = Convert.ToInt32(Console.ReadLine());

switch (day)
{
	case 1:
		Console.WriteLine("monday");
		break;
	case 2:
		Console.WriteLine("Tuesday");
		break;
	case 3:
		Console.WriteLine("Wednesday");
		break;
	case 4:
		Console.WriteLine("Thursday");
		break;
	case 5:
		Console.WriteLine("Friday");
		break;
	case 6:
		Console.WriteLine("Saturday");
		break;
	case 7:
		Console.WriteLine("Sunday");
		break;
	default : Console.WriteLine("Invalid day.");
		break;
}