using System;
using System.Collections.Generic;
using System.Text;

namespace HttpClientDemo.Demos
{
    internal class SingleHttpClientDemo
    {
        const int iterations = 200;
        const string url = "http://localhost:5204/slow";

        public async static Task Run()
        {

            Console.WriteLine("Inspect connections using netstat -ano | findstr :5204 command");
            Console.WriteLine("Choose mode:");
            Console.WriteLine("1 = Recreate a new HttpClient on each iteration");
            Console.WriteLine("2 = Reuse a single HttpClient");

            var choice = Console.ReadLine();

            if (choice == "1")
                await RecreateClient();
            else
                await ReuseHttpClient();

        

            
        }

        private static async Task RecreateClient()
        {
            // Running this code we expect to see a lot of TIME_AWAIT state connections, because the socket are not being reused
            Console.WriteLine("Running BAD scenario...");

            for (int i = 0; i < iterations; i++)
            {
                var client = new HttpClient();

                var response = await client.GetAsync(url);
                var text = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Request {i}: {text}");
            }

        }

        private static async Task ReuseHttpClient()
        {
            // Running this code we expect to see less connections, because the sockets are being used
            Console.WriteLine("Running GOOD scenario...");

            using var client = new HttpClient();

            for (int i = 0; i < iterations; i++)
            {
                var response = await client.GetAsync(url);
                var text = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Request {i}: {text}");
            }
        }
    }
}
