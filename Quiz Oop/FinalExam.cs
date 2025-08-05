using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_Oop
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions, Question[] questions)
            : base(time, numberOfQuestions, questions) { }

        public override void ShowExam()
        {
            Console.WriteLine(" Final Exam ");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.Header}\n{q.Body} (Mark: {q.Mark})");
             
            }
        }

        protected override void EndExam()
        {
            Console.WriteLine("Showing answers and grade\n");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.Header}\nCorrect Answer: {q.RightAnswer.AnswerText}\n");
            }
        }
    }
}