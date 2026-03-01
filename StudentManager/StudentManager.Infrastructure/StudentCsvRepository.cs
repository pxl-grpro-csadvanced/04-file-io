using StudentManager.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Infrastructure
{
    public class StudentCsvRepository
    {
        private readonly string _filePath = "students.csv";

        public StudentCsvRepository()
        {
            if(!File.Exists(_filePath))
            {
                File.Create(_filePath);
            }
        }

        public List<Student> All()
        {
            List<Student> students = new List<Student>();

            using (StreamReader reader = new StreamReader(_filePath))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] values = line.Split(';');

                    Student student = new Student(
                        values[0],
                        values[1]
                    );

                    students.Add(student);
                }
            }

            return students;
        }

        public void Add(Student student)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, true))
            {
                string line = $"{student.FirstName};{student.LastName}";
                writer.WriteLine(line);
            }
        }
    }
}
