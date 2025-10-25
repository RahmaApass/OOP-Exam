using OOP_Exam.AnswerClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.QuestionClasses
{
    internal class TrueAndFalse : Question
    {
        #region constructor
        public TrueAndFalse(string header, string body, int marks, Answer rightAns) 
            : base(header, body, marks, rightAns)
        {
            answers = [new Answer(1,"True"), new Answer(2,"False")];
        }
        public TrueAndFalse() : base("", "", 0, new Answer())
        {
            
        }

        #endregion
        #region methods
        public override void ShowQuestion()
        {
           Console.WriteLine($"{Header}\n{Body}\nMarks: {Marks}");
            foreach (Answer ans in answers)
            {
                Console.WriteLine(ans.ToString());
            }
        }
        public override Question CreateQuestion()
        {
            Console.WriteLine("Enter Question Header:");
            string header = Console.ReadLine() ?? "";

            Console.WriteLine("Enter Question Body:");
            string body = Console.ReadLine() ?? "";

            Console.WriteLine("Enter Marks for the Question:"); 
            int.TryParse(Console.ReadLine() ?? "0",out int marks);

            Console.WriteLine("Enter the Right Answer (True/False):");

            Answer rightAns =new Answer().CreateAnswer();
          

            return new TrueAndFalse(header, body, marks, rightAns);
        }
        public override bool StudentAnswer() 
        {
            Console.WriteLine("Enter your Answer (True/False):");
            Answer studentAns = new Answer();
            studentAns.CreateAnswer();
            return studentAns.CompareTo(RightAnswer) == 1;
        }

        #endregion
    }
}
