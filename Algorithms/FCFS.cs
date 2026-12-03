using System;
using System.Collections.Generic;
using System.Linq;
using Project_OS.Models;

namespace Project_OS.Algorithms
{
    internal class FCFS
    {
        public static SchedulingResult Run(List<Process> processes)
        {
            List<Process> sortedProcesses = processes
                .OrderBy(p => p.ArrivalTime)
                .ToList();

            List<GanttSegment> ganttChart = new List<GanttSegment>();

            int currentTime = 0;

            double totalWaitingTime = 0;
            double totalTurnaroundTime = 0;

            int totalBurstTime = 0;

            foreach (Process process in sortedProcesses)
            {
                totalBurstTime += process.BurstTime;
            }
            foreach (Process process in sortedProcesses)
            {

                if (process.ArrivalTime > currentTime)
                {
                    ganttChart.Add(new GanttSegment(
                        "Idle",
                        currentTime,
                        process.ArrivalTime
                    ));

                    currentTime = process.ArrivalTime;
                }
                int startTime = currentTime;
                currentTime += process.BurstTime;
                int completionTime = currentTime;
                int turnaroundTime = completionTime - process.ArrivalTime;
                int waitingTime = turnaroundTime - process.BurstTime;
                process.CompletionTime = completionTime;
                process.TurnaroundTime = turnaroundTime;
                process.WaitingTime = waitingTime;

                ganttChart.Add(new GanttSegment(
                    process.ProcessID,
                    startTime,
                    completionTime
                ));

                totalWaitingTime += waitingTime;
                totalTurnaroundTime += turnaroundTime;
            }

            double averageWaitingTime = totalWaitingTime / sortedProcesses.Count;

            double averageTurnaroundTime = totalTurnaroundTime / sortedProcesses.Count;

            double cpuUtilization =  (double)totalBurstTime / currentTime * 100;

            return new SchedulingResult(
                sortedProcesses,
                ganttChart,
                averageTurnaroundTime,
                averageWaitingTime,
                cpuUtilization
            );
        }
    }
}