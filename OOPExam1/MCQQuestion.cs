using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, double mark, Answer[] answers) : base(header, body, mark)
        {
            AnswerList = answers;
        }

        public override void DisplayQuation()
        {
            Console.WriteLine($"{Header} : {Body} - {Mark} Marks");
            foreach (var answer in AnswerList)
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
        }
    }
}
