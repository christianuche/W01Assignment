using Newtonsoft.Json;

var student = new

{
     Name = "Christian Uche",
     Course = "CSE 310",
     Semester = "Fall 2026"
};

string json = JsonConvert.SerializeObject(student, Formatting.Indented);

Console.WriteLine("Student Information in JSON Format:");
Console.WriteLine(json);