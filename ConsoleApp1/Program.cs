using System.Diagnostics;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //What is an interface in C#? 
            //An interface in C# is a contract that defines a set of members (methods, properties, events, or indexers)
            //without providing their implementation.
            ////////////////////////////////////////
            //Why do we use interfaces instead of depending on concrete classes directly?
            //Relying directly on classes is a reason for strong correlation.

            //Difficult to modify

            //Difficult to test
            /////////////////////////////////////////////////////////////////////////////////
            //Mention at least three benefits of using interfaces.
            //1-Loose Coupling
            //2-Polymorphism
            //3-Easy nit Testing

            #endregion
            #region Q2
            //a) What is the problem with this design? 
            //The design problem is that both interfaces
            //EnglishSpeaker and IArabicSpeaker define a method with the same name and signature
            ///////////////////////////////////////////////////////
            //How does the class handle it currently?

            //ine current design, the Translator class uses implicit interface implementation :
            //////////////////////////////////////////////////////////
            //b)You solve this by using explicit interface implementation
            ////
            //    class Translator : IEnglishSpeaker, IArabicSpeaker
            //{
            //    void IEnglishSpeaker.Greet()
            //    {
            //        Console.WriteLine("Hello");
            //    }

            //    void IArabicSpeaker.Greet()
            //    {
            //        Console.WriteLine("Ahlan");
            //    }
            //}
            ////////////////////////////////////////////////////////////////
            //c) Can you call Greet() directly on a Translator object?

            // Can you call Greet() directly on a Translator object?
            //no you cannot call Greet() directly like this:u cannot call Greet() directly like this:
            /////////
            //Why not?

            //Because after the fix we used Explicit Interface Implementation.

            ///////////
            //How do you call each version then?

            // You must call them through the interface reference :
            //Translator translator = new Translator();

            //IEnglishSpeaker english = translator;
            //english.Greet();   // Hello

            //IArabicSpeaker arabic = translator;
            //arabic.Greet();    // Ahlan

            #endregion
            #region Q3
            //Shallow Copy

            //A shallow copy creates a new object, but it copies references, not the objects they point to.
            ////////
            ///Deep Copy

            // A deep copy creates a new object and also copies all referenced objects, so everything is independent.
            ///////////////////////
            //Risk of using Shallow Copy with reference-type fields

            //The main risk is unexpected side effects:

            //Two objects share the same referenced data

            //Changing one object silently changes the other

            //Can cause bugs that are hard to trace
            #endregion
            #region Q4

            //Output:
            //ev - Testing
            //QA - Testing

            //Why this happens

            //Shallow copy copies references, not objects themselves.

            //Value types(Title) are independent → changing e2.Title does not affect e1.Title.

            //Reference types(Dept) are shared → changing Dept.Name affects both e1 and e2.



            #endregion
            // a) Open Cinema
            Cinema cinema = new Cinema();
            cinema.Open();

            // b) Create tickets
            StandardTicket t1 = new StandardTicket { MovieName = "Inception", Price = 80, Seat = "A5" };
            VIPTicket t2 = new VIPTicket { MovieName = "Avengers", Price = 200, Fee = 50, Lounge = "Yes" };
            IMAXTicket t3 = new IMAXTicket { MovieName = "Dune", Price = 130, Screen3D = "Yes" };

            // Book all tickets
            t1.Book();
            t2.Book();
            t3.Book();

            // Add to cinema
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            // c) Print all tickets
            cinema.PrintAllTickets();

            // d) Clone VIP ticket
            Console.WriteLine("--- Clone Test ---");
            VIPTicket t4 = (VIPTicket)t2.Clone();
            t4.MovieName = "Interstellar"; // change movie
            t4.Print(); // cloned ticket
            t2.Print(); // original ticket
            Console.WriteLine();

            // e) Cancel one ticket and reprint
            Console.WriteLine("--- After Cancellation ---");
            t1.Cancel();
            t1.Print();
            Console.WriteLine();

            // f) Print array via BookingHelper
            IPrintable[] array = { t1, t2, t3, t4 };
            BookingHelper.PrintAll(array);

            // g) Close Cinema
            cinema.Close();
        }
    }
}
