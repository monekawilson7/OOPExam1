using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public class PracticalExam :Exam
    {
        public PracticalExam(int time, int numQuestions) : base(time, numQuestions)
        { }
         public override void ShowExam()
        {
            Console.WriteLine("Practical Exam");
            foreach (var q in Questions) {
                q.DisplayQuation();
                Console.WriteLine($"Right Answer: {q.RightAnserId}");
                Console.WriteLine();
            }
        }
    }
}
