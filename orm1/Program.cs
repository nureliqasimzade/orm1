using orm1.Models;

namespace orm1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Orm1Context context = new Orm1Context();

            bool run = true;

            while (run)
            {
                Console.WriteLine();
                Console.WriteLine("Menu");
                Console.WriteLine("1. Buy ticket");
                Console.WriteLine("2. Show tickets");
                Console.WriteLine("3. Exit");
                Console.Write("Select option: ");

                int option = int.Parse(Console.ReadLine());

                Console.WriteLine();

                if (option == 1)
                {
                    var cities = context.Cities.ToList();

                    Console.WriteLine("Cities");

                    foreach (var city in cities)
                    {
                        Console.WriteLine(city.Id + " " + city.Name);
                    }

                    Console.WriteLine();
                    Console.Write("Enter city id: ");
                    int cityId = int.Parse(Console.ReadLine());

                    Console.WriteLine();

                    var schedules = context.Schedules
                        .Where(s => s.CityId == cityId)
                        .ToList();

                    Console.WriteLine("Flights");

                    foreach (var schedule in schedules)
                    {
                        Console.WriteLine(
                            schedule.Id + " " +
                            schedule.FlightDate + " " +
                            schedule.FlightTime + " " +
                            schedule.Price
                        );
                    }

                    Console.WriteLine();
                    Console.Write("Enter flight id: ");
                    int scheduleId = int.Parse(Console.ReadLine());

                    Console.WriteLine();

                    var selected = context.Schedules
                        .Where(s => s.Id == scheduleId)
                        .ToList();

                    foreach (var s in selected)
                    {
                        Console.WriteLine(
                            s.FlightDate + " " +
                            s.FlightTime + " " +
                            s.Price + " PilotId:" + s.PilotId
                        );
                    }

                    Console.WriteLine();
                    Console.Write("Confirm buy (yes/no): ");
                    string confirm = Console.ReadLine();

                    if (confirm == "yes")
                    {
                        Ticket ticket = new Ticket();
                        ticket.ScheduleId = scheduleId;
                        ticket.PurchaseDate = DateTime.Now.ToString("yyyy-MM-dd");

                        context.Tickets.Add(ticket);
                        context.SaveChanges();

                        Console.WriteLine("Ticket added");
                    }
                }
                else if (option == 2)
                {
                    var tickets = context.Tickets.ToList();

                    Console.WriteLine("Tickets");

                    foreach (var t in tickets)
                    {
                        Console.WriteLine(
                            t.Id + " " +
                            t.ScheduleId + " " +
                            t.PurchaseDate
                        );
                    }
                }
                else if (option == 3)
                {
                    run = false;
                }
            }
        }
    }
}