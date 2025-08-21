using ExaminationSystem.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public class FinalExam : Exam
    {


        public FinalExam(int time, int numberOfQuestion):base(time, numberOfQuestion)
        {
            
           
        }

        public void AddTrueOrFalseQuesion(string body, int mark, int correctAnswerId) {
            Question trueFalse = new TrueOrFalse(body,mark);
            trueFalse.CorrectAnswerId = correctAnswerId;
            _questions.Add(trueFalse);
        }


    }
}
