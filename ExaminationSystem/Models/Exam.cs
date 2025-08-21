using ExaminationSystem.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Models
{
    public abstract class Exam
    {
        private int _time;
        private int _numberOfQuestions;
        private Stopwatch _stopwatch;
        public List<Question> _questions { get; set; }
        public List<int> _answers { get; set; }

        protected Exam(int time , int numberOfQuestions)
        {
            _time = time;
            _numberOfQuestions = numberOfQuestions;
            _questions = new List<Question>();
            _answers = new List<int>();
            _stopwatch = Stopwatch.StartNew();
        }

        public int Time { 
            get { return _time; }
            set {
                if (value <30 || value >180)
                {
                    throw new ArgumentException(nameof(value), "Time must be between from 30 min to 180 min ");
                }
                _time = value;
            
            }
        }
        public int NumberOfQuestions { 
            get { return _numberOfQuestions; }
            set {
                if (value <= 0)
                {
                    throw new ArgumentException(nameof(value), "Number Of Quesion must be greater than zero");
                }
                _numberOfQuestions = value;
            }
        
        }


        public void AddMsqQuesion(string body, int mark, string Choice1, string Choice2, string Choice3, int correctAnswerId)
        {
            if (_questions.Count >= _numberOfQuestions)
                throw new InvalidOperationException("Cannot add more questions than allowed.");

            Question mCQ = new MCQ(body, mark);
            mCQ.AnswerList.Add(new Answer(1, Choice1));
            mCQ.AnswerList.Add(new Answer(2, Choice2));
            mCQ.AnswerList.Add(new Answer(3, Choice3));

            mCQ.CorrectAnswerId = correctAnswerId;
            _questions.Add(mCQ);
        }
        public  void ShowExam()
        {
            int count = 1;
            for (int i = 0; i < _questions.Count; i++)
            {
                Console.WriteLine($"Quesion #{i + 1}: {_questions[i].Header}\t\t{_questions[i].Mark}\n");

                Console.WriteLine(_questions[i].Body+"?");
                foreach (var choices in _questions[i].AnswerList)
                {
                    Console.WriteLine($"{count++}. {choices.AnswerText}");
                }
                int id = Helper.GetValidIntInput("Enter The Answer Id: ");
                _answers.Add(id);

            }
            Console.Clear();
        }
        public void ShowResult()
        {
            _stopwatch.Stop();
            int studentMark = 0, totalMark = 0;
            for (int i = 0; i < _questions.Count; i++)
            {
                totalMark += (int)_questions[i].Mark;
                Console.WriteLine($"Question {i + 1} : {_questions[i].Body}");

                string studentAnswerText = "No Answer";
                foreach (var ans in _questions[i].AnswerList)
                {
                    if (ans.Id == _answers[i])
                    {
                        studentAnswerText = ans.AnswerText;
                        break;
                    }
                }

                string correctAnswerText = "N/A";
                foreach (var ans in _questions[i].AnswerList)
                {
                    if (ans.Id == _questions[i].CorrectAnswerId)
                    {
                        correctAnswerText = ans.AnswerText;
                        break;
                    }
                }


                Console.WriteLine($"Your Answer   => {studentAnswerText}");
                Console.WriteLine($"Correct Answer => {correctAnswerText}");
                Console.WriteLine($"Time Taken: {_stopwatch.Elapsed.Minutes} min {_stopwatch.Elapsed.Seconds} sec");
                Console.WriteLine();


                if (_answers[i] == _questions[i].CorrectAnswerId)
                {
                    studentMark += (int)_questions[i].Mark;
                }

            }

            Console.WriteLine($"Final Result: {studentMark} / {totalMark}");

            Console.WriteLine("Thank You");

        }


    }
}
