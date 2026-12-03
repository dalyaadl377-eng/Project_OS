using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OS.Models
{
    internal class GanttSegment
    {
        private string processID = "";
        private int startTime;
        private int endTime;
        public GanttSegment()
        {
            processID = "Unknown";
            startTime = 0;
            endTime = 0;
        }
        public GanttSegment(string processID, int startTime, int endTime)
        {
            ProcessID = processID;
            StartTime = startTime;
            EndTime = endTime;
        }
        public string ProcessID
        {
            get { return processID; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    processID = value;
                else
                    Console.WriteLine("Invalid Process ID!");
            }
        }
        public int StartTime
        {
            get { return startTime; }
            set
            {
                if (value >= 0)
                    startTime = value;
                else
                    Console.WriteLine("Start Time cannot be negative!");
            }
        }

        public int EndTime
        {
            get { return endTime; }
            set
            {
                if (value >= startTime)
                    endTime = value;
                else
                    Console.WriteLine("End Time cannot be less than Start Time!");
            }
        }
    }
}
