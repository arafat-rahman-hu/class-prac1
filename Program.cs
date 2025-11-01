using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_prac1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int students = 5;
            double[][] marks = new double[students][]; 

            for (int i = 0; i < students; i++)
            {
                Console.Write("Enter number of courses taken by student : " +(i + 1));
                int courses = int.Parse(Console.ReadLine());

                marks[i] = new double[courses]; 

                for (int j = 0; j < courses; j++)
                {
                    Console.Write("Enter marks (out of 100) for course  : " + (j + 1));
                    marks[i][j] = double.Parse(Console.ReadLine());
                }

                Console.WriteLine();
            }

            Console.WriteLine(" Student Results :- ");

            for (int i = 0; i < 5; i++)
            {
                double total = 0;
                Console.Write("Student "+(i + 1) +"marks: ");
                for (int j = 0; j < marks[i].Length; j++)
                {
                    Console.Write(marks[i][j] + " ");
                    total += marks[i][j];
                }

                double avg = total / marks[i].Length;

                string grade;
                if (avg >= 80) grade = "A";
                else if (avg >= 70) grade = "B";
                else if (avg >= 60) grade = "C";
                else if (avg >= 50) grade = "D";
                else grade = "F";

                Console.WriteLine($"\nAverage: {avg:F2}, Grade: {grade}\n");
            }

        }
    }
}
