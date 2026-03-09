using c__OOP_03;
using CinemaRefactored;
using System.Reflection.Metadata;

namespace c__OOP_05
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region part 01

            #region Q1
            //هو عقد يحدد محموعة ممن البايانات التي يجب ان تحتويها اي كلاس يرث منه وقابل للتعديل

            //  it is a contract that defines a set of data that any class that
            //    inherits from it must contain and implement
            // 1- it allows for multiple inheritance, as a class can implement multiple interfaces
            // 2- it promotes loose coupling, as classes can interact with each other through interfaces rather than concrete implementations
            // 3- it provides a way to achieve abstraction, as interfaces can define methods without implementation, allowing for different implementations in different classes

            //4- manage complexity by providing a clear separation of concerns and defining clear contracts between different parts of the code, making it easier to understand and maintain

            #endregion

            #region Q2
            // 1- //interface has same method and same name 


            //- we can use explicit interface implementation, which allows us to specify which interface's method we want to implement for each method with the same name.


            //    public class Translator : IEnglishSpeaker, IArabicSpeaker
            //
            //
            //    {
            //        void IEnglishSpeaker.Greet()
            //        {
            //            Console.WriteLine("Hello");
            //        }
            //        void IArabicSpeaker.Greet()
            //        {
            //            Console.WriteLine("مرحبا");
            //  
            //    }


            #endregion

            #region Q3

            // shallow copy creates a new object but references the same memory location as the original object,
            // deep copy creates a new object and copies all the values from the original object to the new object, including any objects that are referenced by the original object.
            //we use shallow copy when we want to create a new object that shares the same data as the original object,
            //we use deep copy when we want to create a completely independent object that does not share any data with the original object.
            // the risk of using shallow copy is that if we modify the data in the new object, it will also modify the data in the original object, which can lead to unintended consequences.
            // On the other hand, deep copy can be more time-consuming and memory-intensive than shallow copy, especially if the original object contains a large amount of data or complex objects.
            #endregion

            #region Q4

            // class Department {public string name}
            // class Employee 
            // {
            //  public string name;
            //  public Department department;
            //  public Employee shallowCopy() => (Employee)this.MemberwiseClone();
            // }
            // var emp1 = new Employee { name = "John", department = new Department { name = "HR" } };
            // var emp2 = emp1.shallowCopy();
            // emp2.name = "Jane";
            // emp2.department.name = "IT";

            // Console.WriteLine(emp1.name); // Output: John
            // Console.WriteLine(emp1.department.name); // Output: IT

            // we have an Employee class that contains a reference to a Department object.
            // When we create a shallow copy of the Employee object using the MemberwiseClone method,
            // it creates a new Employee object that references the same Department object as the original Employee object.
            // when we modify the department name in the copied Employee object, it also modifies the department name in the original Employee object, which can lead to unintended consequences.
            // the name of the original Employee object remains unchanged, but the department name is modified in both the original and copied Employee objects because they reference the same Department object in memory.
            // This illustrates the risk of using shallow copy when dealing with reference types.
            // To avoid this issue, we can use deep copy instead of shallow copy, which creates a new Employee object and also creates a new Department object that is independent of the original Department object.
            // This way, modifying the department name in the copied Employee object will not affect the original Employee object.

            #endregion

            #endregion

            #region part 02


            Cinema myCinema = new Cinema(" nile cinema ");
            myCinema.startcinema();

          
            Ticket ticket1 = new StandardTicket("The Batman", 100, "A1");
            Ticket ticket2 = new VIPTicket("The avengers", 150, true);
            Ticket ticket3 = new ImaxTicket("The mist", 200, true);

            

            ticket1.SetPrice(100);
            ticket2.SetPrice(200, 1.5m);
            ticket3.SetPrice(300);

            myCinema.AddTicket(ticket1);
            myCinema.AddTicket(ticket2);
            myCinema.AddTicket(ticket3);
         

            ICloneable copy = (Ticket)ticket2.Clone();

            //Ticket copy = (Ticket)ticket2.deepcopy();
            // copy.MovieName = "The spiderman 2";

            myCinema.PrintTickets();
            Console.WriteLine("deep Copy: " + ((Ticket)copy).PrintTicket());
            Console.WriteLine($" refernce adress : {ticket2.GetHashCode()}");
            Console.WriteLine($" refernce adress : {copy.GetHashCode()}");

            Cinema.ProcessTicket(ticket2);

            Console.WriteLine("Total Tickets: " + Ticket.GetTotalTickets());
            myCinema.stopcinema();

            #endregion
        }
    }
}
