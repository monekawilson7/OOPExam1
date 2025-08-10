using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int RightAnserId { get; set; }
        public Question(string header, string body, double mark) { 
            Header = header;
            Body = body;
            Mark = mark;
        }
        public abstract void DisplayQuation();

    }
}
