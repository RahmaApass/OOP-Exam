using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.QuestionClasses;
namespace OOP_Exam.ExamClasses
{
    internal class PracticalExam : Exam
    {
        
        #region constructor
        public PracticalExam() : base(0, 0, Array.Empty<Question>())
        {
        }
        public PracticalExam(double time, int numOfQuestions, Question[] questions) : base(time, numOfQuestions, questions)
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
            Question[] questions = new MCQ[numOfQuestions];
            for (int i = 0; i < numOfQuestions; i++)
            {
                Console.WriteLine($"Creating Question {i + 1}:");
                Console.WriteLine("Select Question Type: 1. MCQ  2. TrueAndFalse");
                int.TryParse(Console.ReadLine() ?? "0", out int questionType);
                
                for (int j = 0; j <questions.Length ; j++)
                {
                    questions[i]=new MCQ().CreateQuestion();
                }
                
            }
            return new PracticalExam(time, numOfQuestions, questions);
        }

        public override void ShowExam()
        {
            Console.WriteLine($"Exam Time: {Time} minutes\nNumber of Questions: {NumOfQuestions}");
            foreach(Question ques in Questions)
            {
                ques.ShowQuestion();
                ques.StudentAnswer();
            }
            Console.WriteLine("Exam Finished \n Right Answers : ");
            foreach (Question ques in Questions)
            { 
                ques.RightAnswer.ToString();
            }

        }
        #endregion
    }
}
