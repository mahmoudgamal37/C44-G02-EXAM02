using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public abstract class Question
    {
        private string? _header;
        private string? _body;
        private double _mark;
        private int _correctedId;


        public List<Answer> AnswerList;

        protected Question(string? header, string? body, double mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = new List<Answer>();
        }

        #region Properties
        public string? Header
        {
            get { return _header; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(value), "Header must be not null");
                }
                _header = value;
            }
        }
        public string? Body
        {
            get { return _body; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(value), "Body must be not null");
                }
                _body = value;
            }
        }

        public double Mark
        {
            get { return _mark; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException(nameof(value), "Mark must be grater than zero");
                }
                _mark = value;
            }

        }
        public int CorrectAnswerId {

            get
            {
                return _correctedId;
            }
            set {
                if (value <= 0 || value > 3)
                {
                    throw new ArgumentException(nameof(value), "Id Must Be 1 , 2 or 3");
                }
                _correctedId = value;
            }
        
        }

        #endregion





    }
}
