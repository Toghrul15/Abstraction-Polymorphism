using Abstraction___Polymorphism.Models;

//User

User user1 = new User("Toghrul Kangarli", "plioknrhc", "ulopok0T");
User user2 = new User("Abbas Ibragimov","okodjcijwij","jcnjmcj23Po");

user1.ShowInfo();
user2.ShowInfo();

User user3 = new User("Laman", "dcwdve", "oof");

user3.ShowInfo();

Console.WriteLine("---");

//Student
Student stdnt1 = new Student("Timur", 100);
Student stdnt2 = new Student("Gasan", 100);

stdnt1.StudentInfo();
stdnt2.StudentInfo();