using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public class Answer
    {
        private int _id;
        private string? answerText;

        public Answer(int id, string? answerText)
        {
            _id = id;
            this.answerText = answerText;
        }

        public int Id { 
            get { return _id; } 
            set {
                if (value < 0)
                {
                    throw new ArgumentException(nameof(value), "Id must be not null");
                }
                _id = value;
            } 
        }

        public string? AnswerText
        {

            get { return answerText; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                     throw new ArgumentException(nameof(value), "Answer text must be not null");
                }
                answerText = value;

            }
        }
    }
}
