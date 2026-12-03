using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OS.Models
{
    internal class Process
    {
        private string processID = "";
        private int arrivalTime;
        private int burstTime;
        private int priority;
        private int completionTime;
        private int turnaroundTime;
        private int waitingTime;
        public Process()
        {
            processID = "Unknown";
            arrivalTime = 0;
            burstTime = 1;
            priority = 0;
            completionTime = 0;
            turnaroundTime = 0;
            waitingTime = 0;
        }

        public Process(string processID, int arrivalTime, int burstTime, int priority)
        {
            ProcessID = processID;
            ArrivalTime = arrivalTime;
            BurstTime = burstTime;
            Priority = priority;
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
        public int ArrivalTime
        {
            get { return arrivalTime; }
            set
            {
                if (value >= 0)
                    arrivalTime = value;
                else
                    Console.WriteLine("Arrival Time cannot be negative!");
            }
        }
        public int BurstTime
        {
            get { return burstTime; }
            set
            {
                if (value > 0)
                    burstTime = value;
                else
                    Console.WriteLine("Burst Time must be greater than zero!");
            }
        }
        public int Priority
        {
            get { return priority; }
            set
            {
                if (value >= 0)
                    priority = value;
                else
                    Console.WriteLine("Priority cannot be negative!");
            }
        }
        public int CompletionTime
        {
            get { return completionTime; }
            set
            {
                if (value >= 0)
                    completionTime = value;
                else
                    Console.WriteLine("Completion Time cannot be negative!");
            }
        }
        public int TurnaroundTime
        {
            get { return turnaroundTime; }
            set
            {
                if (value >= 0)
                    turnaroundTime = value;
                else
                    Console.WriteLine("Turnaround Time cannot be negative!");
            }
        }
        public int WaitingTime
        {
            get { return waitingTime; }
            set
            {
                if (value >= 0)
                    waitingTime = value;
                else
                    Console.WriteLine("Waiting Time cannot be negative!");
            }
        }
    }
}
