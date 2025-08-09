class Program
{
    static void Main(string[] args)
    {
        List<Question> kenyaQuestions = new List<Question>
        {
            new Question("What is the capital city of Kenya?", "Nairobi"),
            new Question("What is the national language of Kenya?", "Swahili"),
            new Question("Which ocean borders Kenya to the east?", "Indian Ocean"),
            new Question("Who was Kenya's first president?", "Jomo Kenyatta"),
            new Question("How many counties are in Kenya?", "47"),
            new Question("Which is the highest mountain in Kenya?", "Mount Kenya"),
            new Question("What is Kenya's main export crop?", "Tea"),
            new Question("What is the name of Kenya's currency?", "Kenyan Shilling"),
            new Question("In which year did Kenya gain independence?", "1963"),
            new Question("Which animal is on the Kenya coat of arms?", "Lion")
        };

        bool playAgain = true;
        while (playAgain)
        {
            Quiz quiz = new Quiz(kenyaQuestions);
            quiz.Start();

            Console.Write("Do you want to try again? (yes/no): ");
            string answer = Console.ReadLine().Trim().ToLower();
            playAgain = (answer == "yes");
        }

        Console.WriteLine("Thanks for playing the Kenya Citizenship Quiz! 🇰🇪");
    }
}
  

public class Question
{
    public string Text { get; set; }
    public string Answer { get; set; }

    public Question(string text, string answer)
    {
        Text = text;
        Answer = answer;
    }
}
public class Quiz
{
    private List<Question> questions;
    private int score;

    public Quiz(List<Question> questions)
    {
        this.questions = questions;
        score = 0;
    }

    public void Start()
    {
        Console.WriteLine("🇰🇪 Welcome to the Kenya Citizenship Quiz!");
        Console.WriteLine("Answer the following questions:\n");

        // Randomize the questions order
        ShuffleQuestions();

        foreach (var q in questions)
        {
            Console.Write(q.Text + " ");
            string userAnswer = Console.ReadLine().Trim();

            if (userAnswer.Equals(q.Answer, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("✅ Correct!\n");
                score++;
            }
            else
            {
                Console.WriteLine($"❌ Wrong! The correct answer is {q.Answer}.\n");
            }
        }

        Console.WriteLine($"Your final score: {score}/{questions.Count}");
        if (score >= questions.Count / 2)
            Console.WriteLine("🎉 Congratulations! You passed the quiz.\n");
        else
            Console.WriteLine("💡 You might want to study more about Kenya.\n");
    }
    private void ShuffleQuestions()
    {
        Random rng = new Random();
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            var temp = questions[i];
            questions[i] = questions[j];
            questions[j] = temp;
        }
    }
}







