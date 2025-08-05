using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_Oop
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer RightAnswer { get; set; }
        public Answer[] AnswerList { get; set; }
        public Question(string header, string body, int mark, Answer[] answerlist,Answer rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
           AnswerList = answerlist;
            RightAnswer = rightAnswer;
        }
        public abstract void Display();
        
       public override string ToString()
        {
            return $"Question: {Header}\n{Body}\nMark: {Mark}";
        }
    }
}
