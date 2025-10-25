using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.AnswerClass
{
    internal class Answer:IComparable<Answer>
    {
        #region properties
        public int Id { get; set; }
        public string? Text { get; set; }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"{Id}. {Text}";
        }
        public Answer CreateAnswer()
        {
            Console.WriteLine("Enter Answer Id:");
            int.TryParse(Console.ReadLine() ?? "0", out int id);

            Console.WriteLine("Enter Answer Text:");
            string? text = Console.ReadLine();

            return new Answer(id, text);
        }

        public int CompareTo(Answer? Ans)
        {
            if (Ans!=null&&this.Id == Ans.Id&&this.Text==Ans.Text)
                 return 1;
            else
                return 0;
        }
        #endregion
        #region constructor
        public Answer(int id ,string? text)
        {
            Id = id;
            Text = text;
        }
        public Answer()
        {
            
        }
        #endregion
    }
}
