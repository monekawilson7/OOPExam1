using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions) : base(time, numQuestions) { }
        public override void ShowExam()
        {
            Console.WriteLine("Final Exam");
            double totalMark = 0;
            foreach (var q in Questions) {
                q.DisplayQuation();
                Console.WriteLine($"Right Answer: {q.RightAnserId}");
                totalMark+=q.Mark;
                Console.WriteLine();
            }
            Console.WriteLine($"Total Grade: {totalMark}");
        }
    }
}
