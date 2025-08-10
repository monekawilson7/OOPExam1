using System;

namespace OOPExam1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject sub = new Subject(1, "Csharp");
            Exam exam = new FinalExam(60,2);
            exam.Questions.Add(new TrueFalseQuestion("Q1", "OOP", 5) { RightAnserId = 1});
            exam.Questions.Add(new MCQQuestion("Q2", "Advanced", 5,
                new Answer[]
                { 
                new Answer(1,"String"),
                new Answer(2,"int"),
                new Answer(3,"Class"),
                })
            { RightAnserId = 2 });
            sub.CreateExam(exam);
            sub.Exam.ShowExam();
        }
    }
}
