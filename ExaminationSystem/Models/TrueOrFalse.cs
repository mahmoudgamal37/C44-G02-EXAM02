using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public class TrueOrFalse : Question
    {
        public TrueOrFalse(string? body, double mark) : base("True Or False Quesion", body, mark)
        {

            AnswerList = new List<Answer>
            {
                   new Answer(1, "True"),
                   new Answer(2, "False")
            };
        }





    }
}
