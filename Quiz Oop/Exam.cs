    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

namespace Quiz_Oop
{
    internal abstract class Exam
    {
         
            public int Time { get; set; }
            public int NumberOfQuestions { get; set; }
            public Question[] Questions { get; set; }

            private System.Threading.Timer examTimer;
            private int remainingSeconds;

            public Exam(int time, int numberOfQuestions, Question[] questions)
            {
                Time = time;
                NumberOfQuestions = numberOfQuestions;
                Questions = questions;
            }
        protected abstract void EndExam();

        public abstract void ShowExam();
    }
    }