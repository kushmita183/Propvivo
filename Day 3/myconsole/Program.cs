// Console.Write("Enter your name:");
// string?name =Console.ReadLine();

// Console.Write("Enter birth Year:");
// int.TryParse(Console.ReadLine(),out int birthYear);

// Console.WriteLine($"Hi {name},you are roughly{2026-birthYear} years old.");


var attempt = 3;
start:
Console.WriteLine("ENTER YOUR NAME:");
string?name = Console.ReadLine();
if(string.IsNullOrEmpty(name))
{
    attempt--;
    if(attempt==0)
    {
        goto attemptCompleted ;
    }
    else
    {
        Console.WriteLine($"You have {attempt} attempt left");
    }
    goto start;
}

Console.Write("Enter your birth year(yyyy):");
int.TryParse(Console.ReadLine(),out int birthYear);

    Console.WriteLine($"Hey{name},you are roughly {DateTime.Now.Year -birthYear}years old.");

attemptCompleted:
Console.WriteLine($"Your all attempts are over.Please try after some time.Thank you");