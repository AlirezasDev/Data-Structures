using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q1PhoneBook : Processor
    {
        public Q1PhoneBook(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string[], string[]>)Solve);

        public string[] Solve(string[] commands)
        {
            var book = new Dictionary<int, string>();
            var output = new List<string>();

            foreach (string cmd in commands)
            {
                var parts = cmd.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                int number = int.Parse(parts[1]);

                switch (parts[0])
                {
                    case "add":
                        book[number] = parts[2];
                        break;
                    case "del":
                        book.Remove(number);
                        break;
                    case "find":
                        output.Add(book.TryGetValue(number, out string name) ? name : "not found");
                        break;
                }
            }
            return output.ToArray();
        }
    }
}
