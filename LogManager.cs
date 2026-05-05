using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace C_feleves
{
    internal class LogManager
    {
        private ConcurrentBag<LogEntry> logs = new ConcurrentBag<LogEntry>();

        // Regex log feldolgozás
        public void AddFromRaw(string raw)
        {
            string pattern = @"(\d+\.\d+\.\d+\.\d+)\s-\s\[(.*?)\]\s""(GET|POST)""\s(\d{3})";
            Match match = Regex.Match(raw, pattern);

            if (match.Success)
            {
                logs.Add(new LogEntry
                {
                    IP = match.Groups[1].Value,
                    Date = DateTime.Parse(match.Groups[2].Value),
                    Method = match.Groups[3].Value,
                    StatusCode = int.Parse(match.Groups[4].Value)
                });
            }
        }

        // 1. metódus
        public int CountLogs()
        {
            return logs.Count;
        }

        // 2. metódus
        public IEnumerable<LogEntry> GetErrors()
        {
            return logs.Where(l => l.StatusCode >= 400);
        }

        // 3. metódus
        public IEnumerable<LogEntry> GetByMethod(string method)
        {
            return logs.Where(l => l.Method == method);
        }

        // 4. metódus
        public bool ContainsIP(string ip)
        {
            return logs.Any(l => l.IP == ip);
        }

        // 5. metódus
        public LogEntry? FirstLog()
        {
            return logs.FirstOrDefault();
        }

        // 6. metódus
        public void RemoveErrors()
        {
            var filtered = new ConcurrentBag<LogEntry>(logs.Where(l => l.StatusCode < 400));
            logs = filtered;
        }

        // Kiírás foreach-sel
        public void PrintAll()
        {
            foreach (var log in logs)
            {
                Console.WriteLine(log);
            }
        }
    }
}
