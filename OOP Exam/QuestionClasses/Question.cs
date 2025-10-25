using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.AnswerClass;
namespace OOP_Exam.QuestionClasses
{
    internal abstract class Question
    {
        #region properties
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Marks { get; set; }
        public Answer[]? answers { get; set; }
        public Answer? RightAnswer { get; set; }

        #endregion
        #region constructor
        public Question(string header, string body, int marks, Answer rightAns)
        {
            Header = header ?? "";
            Body = body ?? "";
            Marks = marks;
            RightAnswer = rightAns;
        }
        #endregion
        #region methods
        public abstract Question CreateQuestion();
        public abstract void ShowQuestion();
        public abstract bool StudentAnswer();
        #endregion
    }
}
