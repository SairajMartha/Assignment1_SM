using System;
using System.Threading;

/// <summary>
/// Represents the type of pet the user can choose.
/// </summary>
enum PetType
{
    Cat,
    Dog,
    Rabbit,
    Unknown
}

/// <summary>
/// Represents a virtual pet with its stats and actions.
/// The stats are clamped between 1 and 10.
/// </summary>
class Pet
{
    // Properties to store the pet's state
    public string Name { get; private set; }
    public PetType Type { get; private set; }

    // Pet stats, on a scale of 1 to 10
    public int Hunger { get; private set; }     // 1: Full, 10: Starving
    public int Happiness { get; private set; }  // 1: Sad, 10: Very Happy
    public int Health { get; private set; }     // 1: Poor, 10: Excellent

    /// <summary>
    /// Checks if the pet is still alive. A pet is alive if its health is greater than 0.
    /// </summary>
    public bool IsAlive => Health > 0;

    // Constants for stat adjustments to improve code readability
    private const int FeedHungerDecrease = 3;
    private const int FeedHealthIncrease = 1;
    private const int PlayHungerIncrease = 2;
    private const int PlayHappinessIncrease = 3;
    private const int RestHealthIncrease = 2;
    private const int RestHappinessDecrease = 1;
    private const int TimeHungerIncrease = 1;
    private const int TimeHappinessDecrease = 1;
    private const int LowHealthHungerThreshold = 7;
    private const int CriticalHealthHungerThreshold = 9;
    private const int LowHappinessThreshold = 2;
    private const int CriticalHealthThreshold = 3;

    /// <summary>
    /// Initializes a new instance of the Pet class.
    /// </summary>
    /// <param name="name">The name of the pet.</param>
    /// <param name="type">The type of the pet.</param>
    public Pet(string name, PetType type)
    {
        Name = name;
        Type = type;
        // Start with balanced stats
        Hunger = 5;
        Happiness = 5;
        Health = 7;
    }

    /// <summary>
    /// Ensures a value stays within the 1 to 10 range.
    /// </summary>
    /// <param name="value">The value to clamp.</param>
    /// <returns>The clamped value.</returns>
    private int Clamp(int value)
    {
        return Math.Max(1, Math.Min(10, value));
    }

    /// <summary>
    /// Feeds the pet, decreasing hunger and slightly increasing health.
    /// </summary>
    public void Feed()
    {
        Hunger = Clamp(Hunger - FeedHungerDecrease);
        Health = Clamp(Health + FeedHealthIncrease);
        Console.WriteLine($"\nYou fed {Name}. Hunger decreased, health increased a bit.");
    }

    /// <summary>
    /// Plays with the pet, increasing happiness but also slightly increasing hunger.
    /// Refuses to play if the pet is too hungry.
    /// </summary>
    public void Play()
    {
        if (Hunger >= 9)
        {
            Console.WriteLine($"\n{Name} is too hungry to play right now. Try feeding first.");
            return;
        }
        if (Health <= 2)
        {
            Console.WriteLine($"\n{Name} is too unwell to play. Let {Name} rest or feed them.");
            return;
        }

        Happiness = Clamp(Happiness + PlayHappinessIncrease);
        Hunger = Clamp(Hunger + PlayHungerIncrease);
        Console.WriteLine($"\nYou played with {Name}. Happiness increased, but {Name} is a bit hungry now.");
    }

    /// <summary>
    /// Lets the pet rest, improving health and slightly decreasing happiness.
    /// </summary>
    public void Rest()
    {
        Health = Clamp(Health + RestHealthIncrease);
        Happiness = Clamp(Happiness - RestHappinessDecrease);
        Console.WriteLine($"\n{Name} had some rest. Health improved; happiness dropped slightly.");
    }

    /// <summary>
    /// Displays the pet's current stats in a formatted console output.
    /// </summary>
    public void ShowStatus()
    {
        Console.WriteLine($"\n--- {Name}'s Status ---");
        Console.WriteLine($"Type     : {Type}");
        Console.WriteLine($"Hunger   : {Hunger}/10");
        Console.WriteLine($"Happiness: {Happiness}/10");
        Console.WriteLine($"Health   : {Health}/10");
        Console.WriteLine("----------------------");
    }

    /// <summary>
    /// Simulates the passage of time, causing stats to naturally change.
    /// Also handles health deterioration from neglect.
    /// </summary>
    /// <param name="hours">The number of hours to simulate.</param>
    public void PassTime(int hours = 1)
    {
        for (int i = 0; i < hours; i++)
        {
            Hunger = Clamp(Hunger + TimeHungerIncrease);
            Happiness = Clamp(Happiness - TimeHappinessDecrease);

            // Consequences for neglect
            if (Hunger >= CriticalHealthHungerThreshold)
            {
                Health = Clamp(Health - 2);
            }
            else if (Hunger >= LowHealthHungerThreshold)
            {
                Health = Clamp(Health - 1);
            }

            if (Happiness <= LowHappinessThreshold)
            {
                Health = Clamp(Health - 1);
            }

            // Check if the pet has passed away
            if (Health <= 0)
            {
                Health = 0; // Ensure health doesn't go negative
                break;
            }
        }
    }

    /// <summary>
    /// Checks and displays warnings if any stats are at a critical level.
    /// </summary>
    /// <returns>True if a critical warning was shown, otherwise false.</returns>
    public bool CheckCritical()
    {
        bool critical = false;
        if (Hunger >= 9)
        {
            Console.WriteLine($"  Warning: {Name} is extremely hungry!");
            critical = true;
        }
        else if (Hunger >= 7)
        {
            Console.WriteLine($"! Notice: {Name} is quite hungry. Consider feeding.");
            critical = true;
        }

        if (Happiness <= 2)
        {
            Console.WriteLine($"  Warning: {Name} is very unhappy!");
            critical = true;
        }
        else if (Happiness <= 4)
        {
            Console.WriteLine($"! Notice: {Name} is a bit down. Try playing.");
            critical = true;
        }

        if (Health <= 3)
        {
            Console.WriteLine($"  Warning: {Name}'s health is low! Immediate care needed.");
            critical = true;
        }

        return critical;
    }
}

/// <summary>
/// The main program class that contains the console application logic.
/// </summary>
class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("  Welcome to the Virtual Pet Simulator!");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Adopt a pet and take good care of it by feeding, playing, and resting.");
        Console.WriteLine("Each action represents the passing of an hour.");
        Console.WriteLine("Your pet's stats will change over time, so keep an eye on them!\n");

        PetType chosenType = ChoosePetType();
        string name = ChoosePetName();

        var pet = new Pet(name, chosenType);
        Console.WriteLine($"\n You adopted a {pet.Type} named {pet.Name}! Take good care of them.");
        Thread.Sleep(2000);

        while (pet.IsAlive)
        {
            Console.Clear();
            ShowMenu(pet.Name);

            Console.Write("\nChoose an option: ");
            string choice = Console.ReadLine()!.Trim();

            // Handle user choice
            switch (choice)
            {
                case "1":
                    pet.Feed();
                    pet.PassTime(1);
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    break;
                case "2":
                    pet.Play();
                    pet.PassTime(1);
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    break;
                case "3":
                    pet.Rest();
                    pet.PassTime(1);
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    break;
                case "4":
                    pet.ShowStatus();
                    pet.CheckCritical();
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    break;
                case "5":
                    SimulateTimePassage(pet);
                    break;
                case "6":
                    Console.WriteLine("\nThanks for playing — have a good day!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please pick a number from the menu.");
                    Thread.Sleep(1000); // Wait a second before clearing and showing the menu again
                    break;
            }
        }

        // Game over message
        Console.Clear();
        Console.WriteLine($"\nSadly, {pet.Name}'s health has reached zero due to severe neglect.");
        Console.WriteLine($"Game Over. Exiting...");
    }

    /// <summary>
    /// Displays the main menu options to the user.
    /// </summary>
    /// <param name="petName">The name of the pet to display in the menu.</param>
    static void ShowMenu(string petName)
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("          Main Menu: Pet Actions");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"1. Feed {petName}      (Hunger -, Health +)");
        Console.WriteLine($"2. Play with {petName}   (Happiness +, Hunger +)");
        Console.WriteLine($"3. Let {petName} Rest   (Health +, Happiness -)");
        Console.WriteLine("4. Check Pet Status");
        Console.WriteLine("5. Simulate Time Passing");
        Console.WriteLine("6. Exit");
        Console.WriteLine("----------------------------------------");
    }

    /// <summary>
    /// Prompts the user to choose a pet type and validates the input.
    /// </summary>
    /// <returns>The chosen PetType enum value.</returns>
    static PetType ChoosePetType()
    {
        while (true)
        {
            Console.Write("Choose your pet type (cat, dog, rabbit): ");
            string input = Console.ReadLine()!.Trim().ToLower();
            switch (input)
            {
                case "cat": return PetType.Cat;
                case "dog": return PetType.Dog;
                case "rabbit": return PetType.Rabbit;
                default:
                    Console.WriteLine("Invalid type. Please enter 'cat', 'dog', or 'rabbit'.");
                    continue;
            }
        }
    }

    /// <summary>
    /// Prompts the user to enter a name for the pet and validates the input.
    /// </summary>
    /// <returns>The chosen pet name.</returns>
    static string ChoosePetName()
    {
        string name;
        while (true)
        {
            Console.Write("Enter your pet's name: ");
            name = Console.ReadLine()!.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please try again.");
            }
            else
            {
                return name;
            }
        }
    }

    /// <summary>
    /// Prompts the user for a number of hours to simulate and passes the time.
    /// </summary>
    /// <param name="pet">The pet instance to simulate time for.</param>
    static void SimulateTimePassage(Pet pet)
    {
        Console.Write("How many hours should pass? (enter integer >=1): ");
        if (int.TryParse(Console.ReadLine(), out int hours) && hours > 0)
        {
            pet.PassTime(hours);
            Console.WriteLine($"\nSimulated {hours} hour(s) passing.");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a positive integer.");
        }
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
    }
}