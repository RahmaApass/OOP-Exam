using OOP_Exam.SubjectClass;

namespace OOP_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject1 = new Subject(1, "Mathematics", TypeOfExam.final);
            subject1.MakeExam();
            subject1.StartExam();
        }
    }
}
