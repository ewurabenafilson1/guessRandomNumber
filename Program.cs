int[] numbers = new int [51];
for (int i = 0; i <= 50; i++)
{
    numbers[i] = i;
}

int chosenNum = GetRandomNumber(numbers);

int attempts = 4;
Console.WriteLine("Guess a number from 0 to 50: ");
int guess = Convert.ToInt32(Console.ReadLine());

while (attempts > 0 && chosenNum != guess)
{
    if (guess == chosenNum)
    {
        Console.WriteLine("You guessed right!");
        break;
    }
    else
    {
        Console.WriteLine("You guessed wrong!");
        attempts--;
        Console.WriteLine($"You have {attempts} attempts left");

        Console.WriteLine("Guess a number from 0 to 50: ");
        guess = Convert.ToInt32(Console.ReadLine());
    }
}


if (attempts == 0 && chosenNum != guess)
{
    Console.WriteLine("Out of attempts. Sorry!😪");
    Console.WriteLine($"The random number is {chosenNum}. ");
}


static int GetRandomNumber(int[] numbers)
{
    Random random = new Random();
    return numbers[random.Next(numbers.Length)];
}