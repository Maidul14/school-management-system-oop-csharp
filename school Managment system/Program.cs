using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Security;
using System.Collections.Generic;
class ManagementSystem
{

    // ekahne ami interface create korci jeta ami student and teacher class a use korbo 
    interface INotification
    {
        public void SendMassage(string message);
        
    }

    // abstract use korci karon student and teacher class a common jinis hosce name and id 
    public abstract class Person
    {
        private string  Name;
        private int Id;

        // get name er madhime ami private data dakhbo 
        public string GetName()
        {
            return Name;
        }
        // set er madhome ami name set korte pari ar ami akane check korci jate name empty na hoy
        public void SetName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                Name = name;
            }
            else
            {
                Console.WriteLine("Name cannot be empty or whitespace.");
            }
        }
        // same as name er moto get set use korci 
        public int GetId()
        {
            return Id;
        }
        public void SetId(int id)
        {
            if(id <= 0)
            {
                Console.WriteLine("Id must be greater than 0");
                return ;
            }
            else
            {
                Id= id;
            }
        }

        // ekhane ami consutructor use korci jeta name and id set korbe
        public Person(string name, int id)
        {
            SetName(name);
            SetId(id);
        }
        public abstract void DisplayInfo(); // abstract method make kore rakci ja ami pore emplement korbo  
    }

    //student class  make korbo and person , Interface ke inherit korbo 
    class Student : Person , INotification
    {
        private double Marks;

        public double GetMarks()
        {
            return Marks;
        }
        public void SetMarks(double marks)
        {
            if (marks<0 || marks>100)
            {
                Console.WriteLine("Marks must be between 0 and 100.");
            }
            else
            {
                Marks = marks;
            }
        }
        // set get er madhome ami ager moto kaj korbo 
        public string ParentPhone { get; set; }
        public Student(string name, int id, double marks , string grade , string ParentPhone) : base(name, id) {
            SetMarks(marks);
            this.ParentPhone = ParentPhone;
        } // akane ami constructor use korci ar ami akane Base er madhome name and id niye asci 

        public override void DisplayInfo() // abstract method ami override kore implement korci akane 
        {
            Console.WriteLine($"Student Name: {GetName()}, Id: {GetId()}, Marks: {GetMarks()}, Grade: {GetGrade()}");
        }
        public string GetGrade() // ami grade mark er satte comapare kore set korbo 
        {
            if (Marks >= 90)
            {
                return "A";
            }
            else if (Marks >= 80)
            {
                return "B";
            }
            else if (Marks >= 70)
            {
                return "C";
            }
            else if (Marks >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        public void SendMassage(string message) // interface akane ami emplement korci
        {
            Console.WriteLine($"Sms send to {ParentPhone} : {message}");
        }
    }
    // teacher class

    class Teacher : Person, INotification
    { 
        public string Subject { get; set; } // ami akane auto implement property use kore set and get er kaj koreci
        public string Email { get; set; }
        public Teacher(string name, int id, string subject, string email) : base(name, id) 
        {
            Subject = subject;
            Email = email;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Teacher Name: {GetName()}, Id: {GetId()}, Subject: {Subject}, Email: {Email}");
        }
        public void SendMassage(string message)
        {
            Console.WriteLine($"Email send to {Email} : {message}");
        }
    }

    public class School
    {
        public string SchoolName { get; set; }

        private List<Person> people = new List<Person>();

        public School(string schoolName)
        {
            SchoolName = schoolName;
        }
        public void AddPerson(Person P)
        {
            people.Add(P);
            Console.WriteLine($"Yes, {P.GetName()} added to {SchoolName} ");
        }

        public void ShowAll()
        {
            Console.WriteLine($"All people in the school: {SchoolName}");
            if (people.Count == 0)
            {
                Console.WriteLine("No people In the school Please add some people ");
                return;
            }
            foreach (var person in people)
            {
                person.DisplayInfo();
            }
            Console.WriteLine("All people in the school displayed successfully. Total" + people.Count);
        }

        public Person SearchById(int id)
        {
            foreach(var person in people)
            {
                if(person.GetId() == id)
                {
                    return person;
                }
            }
            return null;
        }
        public void NotifyAll(string message)
        {
            Console.WriteLine("Sending notification to all people");
            foreach( var person in people)
            {
                if(person is INotification notificationPerson)
                {
                    notificationPerson.SendMassage(message);
                }
            }
             Console.WriteLine("Notification sent to all people successfully.");
        }
       

    }
        public static void AddStudent(School school)
       {
        Console.Write("Enter Student Name :");
        string name = Console.ReadLine();
        Console.Write("Enter Student Id :");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Enter Student Marks : 0-100");
        double marks = double.Parse(Console.ReadLine());
        Console.Write("Enter Parent Phone Number :");
        string parentPhone = Console.ReadLine();
        Student s = new Student(name, id, marks, "", parentPhone);
        school.AddPerson(s);
        }

        public static void AddTeacher(School school)
        {
        Console.Write("Enter Teacher Name :");
        string name = Console.ReadLine();
        Console.Write("Enter Teacher Id :");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Enter Teacher Subject :");
        string subject = Console.ReadLine();
        Console.Write("Enter Teacher Email :");
        string email = Console.ReadLine();
        Teacher t = new Teacher(name, id, subject, email);
        school.AddPerson(t);
        }

        public static void SearchById(School school)
        {
        Console.Write("Enter Id to search :");
        int id = int.Parse(Console.ReadLine());
        Person person = school.SearchById(id);
        if (person != null)
        {
            Console.WriteLine("Person found:");
            person.DisplayInfo();
        }
        else
        {
            Console.WriteLine("Person not found with Id: " + id);
        }
        }

        public static void Main(string[] args)
        {
        School school = new School("Haragach Ml High school ");
        bool runing = true;
        
        while (runing)
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Teacher");
            Console.WriteLine("3. Show All");
            Console.WriteLine("4. Search By Id");
            Console.WriteLine("5. Notify All");
            Console.WriteLine("6. Exit");
            Console.WriteLine("------------------");
            Console.Write("Enter your choice: 1-6 ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddStudent(school);
                    break;
                case "2":
                    AddTeacher(school);
                    break;
                case "3":
                    school.ShowAll();
                    break;
                case "4":
                    SearchById(school);
                    break;
                case "5":
                    Console.Write("Message :");
                    string msg = Console.ReadLine();
                    school.NotifyAll(msg);
                    break;
                case "6":
                    runing = false;
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("wrong input please enter a valid choice");
                    break;

            }
        }

    
    }      
} 




