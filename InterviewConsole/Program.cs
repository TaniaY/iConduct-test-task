using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class Program
    {
        private const string ServiceUrl = "http://localhost:64014/EmployeeService.svc";

        static void Main(string[] args)
        {
            try
            {
                Run().GetAwaiter().GetResult();
            }
            catch (HttpRequestException exception)
            {
                Console.WriteLine("Request failed: " + exception.Message);
                Console.WriteLine("Start EmployeeService on http://localhost:64014 first.");
            }
            catch (Exception exception)
            {
                Console.WriteLine("Error: " + exception.Message);
            }

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("Press any key to exit.");
                Console.ReadKey();
            }
        }

        private static async Task Run()
        {
            using (var client = new HttpClient())
            {
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("1 - GetEmployeeById");
                    Console.WriteLine("2 - EnableEmployee");
                    Console.WriteLine("0 - Exit");
                    Console.Write("Select action: ");

                    var action = Console.ReadLine();

                    if (action == "0")
                    {
                        return;
                    }

                    if (action == "1")
                    {
                        await GetEmployeeById(client);
                    }
                    else if (action == "2")
                    {
                        await EnableEmployee(client);
                    }
                    else
                    {
                        Console.WriteLine("Unknown action.");
                    }
                }
            }
        }

        private static async Task GetEmployeeById(HttpClient client)
        {
            var id = ReadEmployeeId();
            var response = await client.GetAsync(ServiceUrl + "/GetEmployeeById?id=" + id);

            await PrintResponse(response);
        }

        private static async Task EnableEmployee(HttpClient client)
        {
            var id = ReadEmployeeId();
            var enable = ReadEnableValue();
            var response = await client.PutAsync(
                ServiceUrl + "/EnableEmployee?id=" + id + "&enable=" + enable,
                new StringContent(string.Empty));

            await PrintResponse(response);
        }

        private static int ReadEmployeeId()
        {
            int value;

            while (true)
            {
                Console.Write("Employee ID: ");

                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Enter an existing Employee ID starting from 1.");
            }
        }

        private static int ReadEnableValue()
        {
            while (true)
            {
                Console.Write("Enable employee? (y/n): ");

                var value = Console.ReadLine().Trim().ToLowerInvariant();

                if (value == "y" || value == "yes")
                {
                    return 1;
                }

                if (value == "n" || value == "no")
                {
                    return 0;
                }

                Console.WriteLine("Enter y or n.");
            }
        }

        private static async Task PrintResponse(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine();
            Console.WriteLine("Status: " + (int)response.StatusCode + " " + response.ReasonPhrase);
            Console.WriteLine(content);
        }
    }
}
