

// Q1

class Program01
{
    static void Main()
    {
        System.Text.StringBuilder comma = new System.Text.StringBuilder();

        for (int i = 1; i <= 5000; i++)
        {
            comma.Append("Product-");
            comma.Append(i);

            if (i != 5000)
                comma.Append(",");
        }

        string comma1 = comma.ToString();
        System.Console.WriteLine(comma1.Substring(0, 100));
    }
}

//Q2
class CinemaTicket
{
    static void Main()
    {
        System.Console.WriteLine("Enter Your Age:");
        int age = int.Parse(System.Console.ReadLine());

        System.Console.WriteLine("Enter day of the week (1=Sun, ..., 6=Fri, 7=Sat):");
        int day = int.Parse(System.Console.ReadLine());

        System.Console.Write("Do you have a student ID? (yes/no): ");
        string studentID = System.Console.ReadLine().ToLower();

        double price;

        if (age < 5)
            price = 0;
        else if (age <= 12)
            price = 30;
        else if (age <= 59)
            price = 50;
        else
            price = 25;

        System.Console.WriteLine($"\nBase price: {price} LE");

        if (price > 0 && (day == 6 || day == 7))
        {
            price += 10;
            System.Console.WriteLine("Weekend surcharge: +10 LE");
        }

        if (price > 0 && studentID == "yes")
        {
            double discount = price * 0.2;
            price -= discount;
            System.Console.WriteLine($"Student discount: -{discount} LE (20%)");
        }

        System.Console.WriteLine($"Final Price: {price} LE");
    }
}

//Q3
class Program03
{
    static void Main()
    {
        string fileExtension = ".pdf";
        string fileType;

        switch (fileExtension)
        {
            case ".pdf":
                fileType = "PDF Document";
                break;
            case ".doc":
            case ".docx":
                fileType = "Word Document";
                break;
            case ".xls":
            case ".xlsx":
                fileType = "Excel Spreadsheet";
                break;
            case ".jpg":
            case ".png":
            case ".gif":
                fileType = "Image File";
                break;
            default:
                fileType = "Unknown File Type";
                break;
        }

        System.Console.WriteLine(fileType);
    }
}

// Q4
class Program04
{
    static void Main()
    {
        int temperature = 20;

        string weatherAdvice = (temperature < 0) ? "Freezing! Stay indoors." :
                               (temperature < 15) ? "Cold. Wear a jacket." :
                               (temperature < 25) ? "Pleasant weather." :
                               (temperature < 35) ? "Warm. Stay hydrated." :
                               "Hot! Avoid sun exposure.";

        System.Console.WriteLine(weatherAdvice);
    }
}

// Q5
class PasswordValidation
{
    static void Main()
    {
        int attemptCount = 0;
        string password = "";
        bool isValid = false;

        do
        {
            System.Console.Write("Enter your password: ");
            password = System.Console.ReadLine();
            attemptCount++;

            if (password.Length < 8)
                System.Console.WriteLine("Password must be at least 8 characters long.");
            else if (password.Contains(" "))
                System.Console.WriteLine("Password must not contain spaces.");
            else if (!HasUppercase(password))
                System.Console.WriteLine("Password must contain at least one uppercase letter.");
            else if (!HasDigit(password))
                System.Console.WriteLine("Password must contain at least one digit.");
            else
            {
                isValid = true;
                System.Console.WriteLine("Password accepted!");
            }

            if (!isValid && attemptCount >= 5)
            {
                System.Console.WriteLine("Account locked due to too many failed attempts.");
                break;
            }
        }
        while (!isValid);
    }

    static bool HasUppercase(string input)
    {
        foreach (char c in input)
        {
            if (char.IsUpper(c))
                return true;
        }
        return false;
    }

    static bool HasDigit(string input)
    {
        foreach (char c in input)
        {
            if (char.IsDigit(c))
                return true;
        }
        return false;
    }
}

//Q6
class Program06
{
    static void Main()
    {
        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

        System.Console.WriteLine("Failing scores (below 50):");
        foreach (int score in scores)
        {
            if (score < 50)
                System.Console.WriteLine(score);
        }

        System.Console.WriteLine("\nFirst score above 90:");
        bool foundAbove90 = false;
        foreach (int score in scores)
        {
            if (score > 90)
            {
                System.Console.WriteLine(score);
                foundAbove90 = true;
                break;
            }
        }
        if (!foundAbove90)
            System.Console.WriteLine("No score above 90 found.");

        int totalScore = 0;
        int validScoresCount = 0;

        foreach (int score in scores)
        {
            if (score >= 40)
            {
                totalScore += score;
                validScoresCount++;
            }
        }

        if (validScoresCount > 0)
        {
            double average = (double)totalScore / validScoresCount;
            System.Console.WriteLine($"\nAverage of valid scores (>=40): {average:F2}");
        }
        else
            System.Console.WriteLine("\nNo valid scores to calculate average.");
    }
}
