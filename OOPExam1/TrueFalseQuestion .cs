using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(String header, string body, double mark) : base(header, body, mark)
        {
            AnswerList = new Answer[2]
                    { 
                    new Answer(1, "True"),
                    new Answer(2, "False")
                    };
        }
        public override void DisplayQuation()
        {
            Console.WriteLine($"{Header} : {Body} - {Mark} Marks");
            foreach (var answer in AnswerList)
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
        }
    }
}
