using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_Oop
{
    internal class Subject
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(int subjectID, string subjectName, Exam exam)
        {
            SubjectID = subjectID;
            SubjectName = subjectName;
            Exam = exam;
        }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public override string ToString()
        {
            return $"Subject ID: {SubjectID}\nSubject Name: {SubjectName}";
        }
    }
}
