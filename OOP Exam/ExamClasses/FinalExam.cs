using OOP_Exam.QuestionClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.ExamClasses
{
    internal class FinalExam : Exam
    {
        #region properties
        public int TotalMarks { get; set; }
        #endregion
        #region constructor
        public FinalExam(double time, int numOfQuestions, QuestionClasses.Question[] questions)
            : base(time, numOfQuestions, questions)
        {
        }

        public FinalExam() : base(0, 0, Array.Empty<Question>())
        {
        }
        #endregion
        #region methods
        public override Exam CreateExam()
        {
            Console.WriteLine("Enter Time of Exam");
            double.TryParse(Console.ReadLine() ?? "0", out double time);
            Console.WriteLine("Enter Number of Questions:");
            int.TryParse(Console.ReadLine() ?? "0", out int numOfQuestions);
            Question[] questions1 = new MCQ[numOfQuestions/2+numOfQuestions%2];
            Question[] questions2 = new TrueAndFalse[numOfQuestions / 2];
            for (int i = 0; i < questions1.Length; i++)
            {
                Console.WriteLine($"Creating MCQ Question {i + 1}:");
                questions1[i]= new MCQ().CreateQuestion();
            }
            for (int i = 0; i < questions2.Length; i++)
            {
                Console.WriteLine($"Creating TrueAndFalse Question {i + 1}:");
                questions2[i] = new TrueAndFalse().CreateQuestion();
            }
            return new FinalExam(time, numOfQuestions, questions1.Concat(questions2).ToArray());
        }

        public override void ShowExam()
        {
           Console.WriteLine($"Exam Time: {Time} minutes\nNumber of Questions: {NumOfQuestions}");
            foreach (Question ques in Questions)
            {
                ques.ShowQuestion();
                if( ques.StudentAnswer())
                    TotalMarks += ques.Marks;
            }
            Console.WriteLine($"Exam Finished \n Total Marks Obtained: {TotalMarks}");
        }
        #endregion
    }
}
