using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPExam1
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public int TimeOfExam { get; set; }
        public int NumOfQuestions { get; set; }
        public List<Question> Questions { get; set; }
        public Exam(int time, int numQuestions) {
            TimeOfExam = time;
            NumOfQuestions = numQuestions;
            Questions = new List<Question>();
        }
        public abstract void ShowExam();
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        public int CompareTo(Exam other)
        { 
            return TimeOfExam.CompareTo(other.TimeOfExam);
        }
        public override string ToString()
        {
            return $"Exam Time: {TimeOfExam}, Questions: {NumOfQuestions}";
        }
    }
}
