using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.QuestionClasses;
namespace OOP_Exam.ExamClasses
{
    internal abstract class Exam
    {
        #region properties
        public double Time { get; set; }
        public int NumOfQuestions { get; set; }
        public Question[]? Questions { get; set; }
        #endregion
        #region constructor
        public Exam(double time, int numOfQuestions, Question[] questions)
        {
            Time = time;
            NumOfQuestions = numOfQuestions;
            Questions = questions;
        }
        #endregion
        #region methods
        public abstract Exam CreateExam();
        public abstract void ShowExam();
        #endregion
    }
}
