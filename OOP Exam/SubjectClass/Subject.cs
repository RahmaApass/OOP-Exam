using OOP_Exam.ExamClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.ExamClasses;
namespace OOP_Exam.SubjectClass
{
    internal class Subject
    {

       
        #region properties
        public int Id { get; set; }
        public string? Name { get; set; }
        public Exam? exam { get; set; }

        #endregion
        #region constructor
        public Subject(int id, string name, TypeOfExam t) 
        {
            if(t==TypeOfExam.final)
            exam = new FinalExam();
            else
                exam = new PracticalExam();
            Id = id;
            Name = name;
        }
        
        #endregion
        #region methods
        public override string ToString()
        {
            return $"Subject Id: {Id}, Name: {Name}";
        }
        public void ChooseTypeOfExam(Exam ex)
        {
            exam = ex;
            Console.WriteLine($"Chosen exam type for subject {Name}: {exam.GetType().Name}");
        }
        public void MakeExam()
        {
            Console.WriteLine($"Making exam for subject: {Name}");
            exam.CreateExam();
        }
        public void StartExam()
        {
            Console.WriteLine($"Starting exam for subject: {Name}");
            exam.ShowExam();

        }
        #endregion
    }
}
