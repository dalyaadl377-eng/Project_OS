using System;
using System.Collections.Generic;
using Project_OS.Models;
using Project_OS.Algorithms;

namespace Project_OS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== CPU Scheduling Simulator ==========");
            Console.WriteLine("1. FCFS");
            Console.WriteLine("2. SJF (Non-Preemptive)");
            Console.WriteLine("3. Priority (Non-Preemptive)");
            Console.WriteLine("4. Round Robin");

            Console.Write("\nEnter your choice: ");
            int choice = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("\nEnter Number of Processes: ");
            int numberOfProcesses = int.Parse(Console.ReadLine() ?? "0");

            List<Process> processes = new List<Process>();

            for (int i = 0; i < numberOfProcesses; i++)
            {
                Console.WriteLine("\nEnter Process P" + (i + 1));

                string processID = "P" + (i + 1);

                Console.Write("Arrival Time: ");
                int arrivalTime = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Burst Time: ");
                int burstTime = int.Parse(Console.ReadLine() ?? "0");

                int priority = 0;

                if (choice == 3)
                {
                    Console.Write("Priority: ");
                    priority = int.Parse(Console.ReadLine() ?? "0");
                }

                Process process = new Process(
                    processID,
                    arrivalTime,
                    burstTime,
                    priority
                );

                processes.Add(process);
            }


            SchedulingResult? result = null;

            switch (choice)
            {
                case 1:
                    result = FCFS.Run(processes);
                    break;

                case 2:
                    result = SJF.Run(processes);
                    break;

                case 3:
                    result = PriorityNonPreemptive.Run(processes);
                    break;

                case 4:
                    Console.Write("Enter Time Quantum: ");
                    int quantum = int.Parse(Console.ReadLine());
                    result = RoundRobin.Run(processes , quantum);
                    break;

                default:
                    Console.WriteLine("\nInvalid Choice!");
                    break;
            }

            if (result != null)
            {
                Console.WriteLine("\n========== " +
                    (choice == 1 ? "FCFS" : "Scheduling") +
                    " Results ==========");

                Console.WriteLine("PID\tAT\tBT\tCT\tTAT\tWT");

                foreach (Process process in result.Processes)
                {
                    Console.WriteLine(
                        process.ProcessID + "\t" +
                        process.ArrivalTime + "\t" +
                        process.BurstTime + "\t" +
                        process.CompletionTime + "\t" +
                        process.TurnaroundTime + "\t" +
                        process.WaitingTime
                    );
                }

                Console.WriteLine("\nAverage Waiting Time: " +
                    result.AverageWaitingTime);

                Console.WriteLine("Average Turnaround Time: " +
                    result.AverageTurnaroundTime);

                Console.WriteLine("CPU Utilization: " +
                    result.CPUUtilization + "%");

                Console.WriteLine("\n========== Gantt Chart ==========");

                List<int> widths = new List<int>();

                foreach (GanttSegment segment in result.GanttChart)
                {
                    int width = (segment.EndTime - segment.StartTime) * 3;

                    if (width < segment.ProcessID.Length + 2)
                    {
                        width = segment.ProcessID.Length + 2;
                    }

                    widths.Add(width);
                }

                for (int i = 0; i < result.GanttChart.Count; i++)
                {
                    Console.Write("+");
                    Console.Write(new string('-', widths[i]));
                }
                Console.WriteLine("+");

                for (int i = 0; i < result.GanttChart.Count; i++)
                {
                    string processID = result.GanttChart[i].ProcessID;

                    int spaces = (widths[i] - processID.Length) / 2;

                    Console.Write("|");
                    Console.Write(new string(' ', spaces));
                    Console.Write(processID);
                    Console.Write(new string(' ', widths[i] - spaces - processID.Length));
                }
                Console.WriteLine("|");

                for (int i = 0; i < result.GanttChart.Count; i++)
                {
                    Console.Write("+");
                    Console.Write(new string('-', widths[i]));
                }
                Console.WriteLine("+");

                for (int i = 0; i < result.GanttChart.Count; i++)
                {
                    Console.Write(
                        result.GanttChart[i].StartTime.ToString().PadRight(widths[i] + 1)
                    );
                }

                Console.WriteLine(
                    result.GanttChart[result.GanttChart.Count - 1].EndTime
                );
            }
        }
    }
}