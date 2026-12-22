using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace newtonsoft
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Fees { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Student student = new Student()
            {
                Id = 1,
                Name = "Rahul",
                Course = "Dot Net",
                Fees = 25000
            };

            // Convert object into JSON
            string json = JsonConvert.SerializeObject(student);

            Console.WriteLine(json);

             json = JsonConvert.SerializeObject(
    student,
    Formatting.Indented
);

            Console.WriteLine(json);



           

            string json1 = @"{
    'Id': 1,
    'Name': 'Sumit Chaturvedi',
    'Course': 'Dot Net',
    'Fees': 25000
}";

            // Convert JSON into C# object
             student = JsonConvert.DeserializeObject<Student>(json);

            Console.WriteLine(student.Id);
            Console.WriteLine(student.Name);
            Console.WriteLine(student.Course);
            Console.WriteLine(student.Fees);
        }
    }
}
