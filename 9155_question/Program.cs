using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9155_question
{
    using System;

    public class Program
    {
        public static void Main(string[] args)
        {
            // Create some customers
            Customer c1 = new Customer("Alice", 6); // VIP
            Customer c2 = new Customer("Bob", 3);  // Not VIP
            Customer c3 = new Customer("Charlie", 8); // VIP

            // Create some calls
            Node<Call> calls = new Node<Call>(new Call(c1, 250)); // Not urgent
            calls.SetNext(new Node<Call>(new Call(c2, 400)));     // Urgent
            calls.GetNext().SetNext(new Node<Call>(new Call(c3, 100))); // Urgent (VIP)

            // Correct GenerateUrgent implementation
            int threshold = 300;
            Node<Call> correctUrgentCalls = GenerateUrgent(calls, threshold);
            Console.WriteLine("Correct Urgent Calls:");
            PrintCallList(correctUrgentCalls);


            // Modify the original call list
            calls.GetNext().GetValue().SetSeconds(50); // Modify the seconds of an urgent call in the original list


            // Print the modified original list and check the copy
            Console.WriteLine("\nOriginal Call List (After Modification):");
            PrintCallList(calls);


            // Test MaxVIPWait (parameterless instance method)
            CallCenter callCenter = new CallCenter();
            callCenter.SetCallList(calls);
            Customer maxVip = callCenter.MaxVIPWait();

            if (maxVip != null)
                Console.WriteLine($"VIP customer with the longest wait: {maxVip.GetName()}");
            else
                Console.WriteLine("No VIP customers found.");

        }

        public static Node<Call> GenerateUrgent(Node<Call> head, int threshold) //סעיף א
        {
            return null;
        }

        public static void PrintCallList(Node<Call> head)
        {
            while (head != null)
            {
                Console.WriteLine($"Call: {head.GetValue().GetCustomer().GetName()}, Waiting Time: {head.GetValue().GetSeconds()}");
                head = head.GetNext();
            }
        }
    }

    public class CallCenter
    {
        private Node<Call> callList; // Field to store the head of the call list

        public void SetCallList(Node<Call> head) { callList = head; }

        public Customer MaxVIPWait() //סעיף ב
        {
            return null;
        }
    }

    public class Customer
    {
        private string name;
        private int yearsAsMember;

        public Customer(string name, int yearsAsMember)
        {
            this.name = name;
            this.yearsAsMember = yearsAsMember;
        }

        public string GetName() { return name; }
        public bool IsVIP() { return yearsAsMember > 5; }
        public int GetYearsAsMember() { return yearsAsMember; }
    }

    public class Call
    {
        private Customer customer;
        private int seconds;

        public Call(Customer customer, int seconds)
        {
            this.customer = customer;
            this.seconds = seconds;
        }

        public Call(Call original)
        {
            this.customer = original.customer; // Sharing the same customer object
            this.seconds = original.seconds;
        }

        public Customer GetCustomer() { return customer; }
        public int GetSeconds() { return seconds; }
        public void SetSeconds(int seconds) { this.seconds = seconds; }
    }



}
