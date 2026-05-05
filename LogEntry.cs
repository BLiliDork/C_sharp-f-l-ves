using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_feleves
{
    internal class LogEntry
    {
        public string IP { get; set; } = "";
        public DateTime Date { get; set; }
        public string Method { get; set; } = "";
        public int StatusCode { get; set; }

        public override string ToString()
        {
            return $"{IP} - {Date} - {Method} - {StatusCode}";
        }
    }
}
