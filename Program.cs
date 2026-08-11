using System;

namespace G_NET_56_EFCore_02
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var dbContext = new AppDbContext())
            {
                // Ensure Database Created for Testing
                dbContext.Database.EnsureCreated();
                Console.WriteLine("EventHub Database and Configurations created successfully!");
            }
        }
    }
}