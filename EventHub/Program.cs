using EventHub.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using EventHubContext context = new EventHubContext();

            Console.WriteLine("Database Connected");
        }
    }
}
