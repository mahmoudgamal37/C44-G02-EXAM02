using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestion) : base(time, numberOfQuestion)
        {
           
        }

    }
}
