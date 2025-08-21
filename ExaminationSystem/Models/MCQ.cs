using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public class MCQ : Question
    {

        public MCQ(string? body, double mark) : base("MCQ Quesion", body, mark)
        {
        }

        
    }

}
