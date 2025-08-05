namespace Quiz_Oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Answer[] q1Answers = {
        new Answer(1, "C#"),
        new Answer(2, "Java"),
        new Answer(3, "Python"),
        new Answer(4, "C++")
    };
            Question q1 = new MCQQuestion("Q1", "Which language is used for .NET?", 5, q1Answers, q1Answers[0]);

            Answer[] q2Answers = {
        new Answer(1, "3.14"),
        new Answer(2, "2.17"),
        new Answer(3, "1.61")
    };
            Question q2 = new MCQQuestion("Q2", "What is the value of Pi approximately?", 5, q2Answers, q2Answers[0]);

            Answer[] q3Answers = {
        new Answer(1, "Pacific Ocean"),
        new Answer(2, "Atlantic Ocean"),
        new Answer(3, "Indian Ocean")
    };
            Question q3 = new MCQQuestion("Q3", "Which is the largest ocean in the world?", 5, q3Answers, q3Answers[0]);
            Answer[] q4Answers = {
        new Answer(1, "True"),
        new Answer(2, "False")
    };
            Question q4 = new TrueFalseQuestion("Q4", "The Earth is flat?", 5, q4Answers, q4Answers[1]);

            Answer[] q5Answers = {
        new Answer(1, "True"),
        new Answer(2, "False")
    };
            Question q5 = new TrueFalseQuestion("Q5", "Water boils at 100°C at sea level.", 5, q5Answers, q5Answers[0]);

            Answer[] q6Answers = {
        new Answer(1, "True"),
        new Answer(2, "False")
    };
            Question q6 = new TrueFalseQuestion("Q6", "The Moon is a star.", 5, q6Answers, q6Answers[1]);
            Console.WriteLine("Choose exam type:\n1 - Final Exam\n2 - Practical Exam");
            string choice = Console.ReadLine();

            Question[] questions;
            if (choice == "1")
            {
                questions = new Question[] { q1, q2, q3, q4, q5, q6 };
            }
            else
            {
                questions = new Question[] { q1, q2, q3 };
            }

            Exam exam;
            if (choice == "1")
                exam = new FinalExam(3, questions.Length, questions); 
            else
                exam = new PracticalExam(3, questions.Length, questions);

            int score = 0;
            foreach (var q in questions)
            {
                q.Display();
                Console.Write("Enter your answer: ");
                int ansId = int.Parse(Console.ReadLine());

                var chosenAnswer = q.AnswerList.First(a => a.AnswerId == ansId);
                if (chosenAnswer == q.RightAnswer)
                    score += q.Mark;
            }

            if (exam is FinalExam)
            {
                Console.WriteLine($"\nYour total score: {score}/{questions.Sum(q => q.Mark)}");
            }
            Console.ReadLine();
        }
    }
}