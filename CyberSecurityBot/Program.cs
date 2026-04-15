
using System;
using System.Media;

class Chatbot
{
    // Property for chatbot's name
    public string Name { get; set; }

    // Constructor to initialize chatbot with a name
    public Chatbot(string name)
    {
        Name = name;
    }

    // Method to play the voice greeting
    public void PlayVoiceGreeting()
    {
        try
        {
            string filePath = "greeting.wav";
            SoundPlayer player = new SoundPlayer(filePath);
            player.PlaySync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error playing greeting: " + ex.Message);
        }
    }

    // Method to display ASCII art
    public void DisplayAsciiArt()
    {
        Console.WriteLine(@"
        ____      _            _______       ________       _______   
  /       \     /        \     /       \  
 /$$$$$$$  |   /$$$$$$$$  |   /$$$$$$$  | 
 $$ |__$$ |   $$ |__$$ |   $$ |__$$ |   
 $$    $$/    $$    $$/    $$    $$ |   
 $$$$$$/     $$$$$$/      $$$$$$/  |   
 $$ |        $$ |         $$ |__$$ |   
 $$ |        $$ |         $$    $$/    
 $$/         $$/           $$$$$$/     
                             |___/         
        ");
    }

    // Method to handle user interaction
    public void GreetUser()
    {
        Console.Write("Please enter your name: ");
        string userName = Console.ReadLine();
        Console.WriteLine($"Welcome, {userName}! I'm {Name}, your Cybersecurity Awareness Bot.");
    }

    // Method to provide cybersecurity-related responses
    public void RespondToUser()
    {
        Console.Write("Ask me a question: ");
        string question = Console.ReadLine().ToLower();

        switch (question)
        {
            case "how are you?":
                Console.WriteLine("I'm a bot, but I'm here to help you stay safe online!");
                break;
            case "what's your purpose?":
                Console.WriteLine("I provide cybersecurity awareness and best practices.");
                break;
            case "what can I ask you about?":
                Console.WriteLine("You can ask me about password safety, phishing, and safe browsing.");
                break;
            default:
                Console.WriteLine("I didn't quite understand that. Could you rephrase?");
                break;

                static string GetUserInput()
                {
                    string input;
                    do
                    {
                        Console.Write("Enter a valid query: ");
                        input = Console.ReadLine().Trim();
                    } while (string.IsNullOrEmpty(input)); // Ensure input is not empty

                    return input;
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Welcome to CyberSecurity Chatbot!");
                Console.ResetColor();

                static void TypeEffect(string text)
                {
                    foreach (char c in text)
                    {
                        Console.Write(c);
                        System.Threading.Thread.Sleep(50); // Delay for effect
                    }
                    Console.WriteLine();
                }

        }
    }
}


class Program
{
    static void Main()
    {
        // Create an instance of the chatbot
        Chatbot bot = new Chatbot("CyberSecurityBot");

        // Play voice greeting
        bot.PlayVoiceGreeting();

        // Display ASCII Art
        bot.DisplayAsciiArt();

        // Greet user
        bot.GreetUser();

        // Handle user questions
        bot.RespondToUser();
    }
}
