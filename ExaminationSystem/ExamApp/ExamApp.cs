using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExaminationSystem.Utils;
using ExaminationSystem.Models;

namespace ExaminationSystem.ExamApp
{
    public class ExamApplication
    {

        public void Run() {

            int userInput , questoinInputType = 0;
            do
            {
            Console.WriteLine("Please enter the type of exam: ");
            Console.WriteLine("1. Practical exam");
            Console.WriteLine("2. Final exam");
            Console.WriteLine("3. Exit");
             userInput = Helper.GetValidIntInput("Your choice: ");

            if (userInput == 1)
            {
                    int time;
                    do
                    {
                        Console.WriteLine("Please enter the time for the exam (30 min to 180 min)?");
                        time = Helper.GetValidIntInput("time: "); 
                    } while (time <30 || time >180);
                    Console.WriteLine("Please enter the number of questions?");
                    int numberOfQuesion = Helper.GetValidIntInput("Number of quesion: ");
                    PracticalExam practicalExam = new PracticalExam(time, numberOfQuesion);
                    Console.Clear();
                    int count = 1;

                    do
                    {
                        Console.WriteLine("MCQ Question");
                        AddMCQQuesion(practicalExam);
                   
                        count++;
                    } while (count <= numberOfQuesion);


                    Console.Clear();

                    Console.WriteLine("Do You Want To Start Exam?(Yes | No)");
                    bool startInput = Helper.GetValidBoolInput("Your Choice: ");
                    Console.Clear();
                    Question question;
                    if (startInput)
                    {
                        practicalExam.ShowExam();
                        practicalExam.ShowResult();

                    }
                    else
                    {
                        Environment.Exit(0);

                    }

                }
            else if (userInput == 2)
            {
                    int time;
                    do
                    {
                        Console.WriteLine("Please enter the time for the exam (30 min to 180 min)?");
                        time = Helper.GetValidIntInput("time: ");
                    } while (time < 30 || time > 180);
                    Console.WriteLine("Please enter the number of questions?");
                    int numberOfQuesion = Helper.GetValidIntInput("Number of quesion: ");
                    FinalExam finalExam = new FinalExam(time , numberOfQuesion);
                    Console.Clear();
                    int count = 1;
                    do
                    {
                        Console.WriteLine("Please enter the type of questions: ");
                        Console.WriteLine("1. MCQ Question");
                        Console.WriteLine("2. True or False");
                        Console.WriteLine("3. Exit");
                        questoinInputType = Helper.GetValidIntInput("Your choice: ");

                        if (questoinInputType == 1)
                        {
                            Console.WriteLine("MCQ Question");
                            AddMCQQuesion(finalExam);
                        }
                        else if (questoinInputType == 2)
                        {
                            Console.WriteLine("True Or False Question");
                            AddTrueFalseuesion(finalExam);
                        }
                        else if (questoinInputType == 3)
                        {
                            Console.WriteLine("Exiting program...");
                            Environment.Exit(0);
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice, your choice must be (1 , 2 , 3 and 4) try again!\n\n");

                        }
                        count++;
                    } while (count <= numberOfQuesion || userInput != 1 && userInput != 2 && userInput != 3);
                    Console.Clear ();

                    Console.WriteLine("Do You Want To Start Exam?(Yes | No)");
                    bool startInput = Helper.GetValidBoolInput("Your Choice: ");
                    Console.Clear();
                    Question question;
                    if (startInput)
                    {
                        finalExam.ShowExam();
                        finalExam.ShowResult();
                       
                    }
                    else { 
                    Environment.Exit(0);
                    
                    }

                }
            else if (userInput == 3)
            {
                    Console.WriteLine("Exiting program...");
                    Environment.Exit(0);
            }
            else {
                    Console.WriteLine("Invalid choice, your choice must be (1 , 2 and 3) try again!\n\n");
                }

            } while (userInput != 1 && userInput != 2);

            
        }



        private static void AddMCQQuesion(Exam exam)
        {
            Console.WriteLine("Please enter body of question?");
            string body = Helper.GetValidStringInput("Body: ");
            Console.WriteLine("Please enter question mark?");
            int questionMark = Helper.GetValidIntInput("Mark: ");
            Console.WriteLine("Please enter Choices?");
            string Choice1 = Helper.GetValidStringInput("Choice 1: ");
            string Choice2 = Helper.GetValidStringInput("Choice 2: ");
            string Choice3 = Helper.GetValidStringInput("Choice 3: ");
            int rightAnswerId = Helper.GetValidIntInput("Right Answer Id: ");
            exam.AddMsqQuesion(body, questionMark, Choice1 , Choice2 , Choice3, rightAnswerId);

        }
        private static void AddTrueFalseuesion(FinalExam finalExam)
        {
            Console.WriteLine("Please enter body of question?");
            string body = Helper.GetValidStringInput("Body: ");
            Console.WriteLine("Please enter question mark?");
            int questionMark = Helper.GetValidIntInput("Mark: ");
            Console.WriteLine("Right Answer Id: ");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
            int rightAnswerId = Helper.GetValidIntInput("Right Choice: ");
              
            finalExam.AddTrueOrFalseQuesion(body, questionMark,rightAnswerId);

        }

    }
}
