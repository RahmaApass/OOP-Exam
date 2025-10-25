using OOP_Exam.AnswerClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.QuestionClasses
{
    internal class MCQ : Question
    {
        #region constructor
        public MCQ(string header, string body, int marks, Answer[] answerList,Answer ans)
            : base(header, body, marks, ans)
        {
            answers = answerList;  
        }

        public MCQ() : base("", "", 0, new Answer())
        {
            answers = new Answer[4];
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
            int.TryParse(Console.ReadLine() ?? "0", out int marks);

            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"Enter Answer {i + 1} :");
                
                answers[i] =new Answer().CreateAnswer();
            }
            Console.WriteLine("Enter the Right Answer From Available Answers(1,2,3,4):");
            int.TryParse(Console.ReadLine() ?? "0", out int rightAnsIndex);
            Answer rightAns = (rightAnsIndex < 5 && rightAnsIndex > 0) ? answers[rightAnsIndex - 1] : answers[0];
            return new MCQ(header, body, marks, answers, rightAns);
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
