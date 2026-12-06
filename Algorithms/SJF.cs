using System;
using System.Collections.Generic;
using System.Linq;
using Project_OS.Models;

namespace Project_OS.Algorithms
{
    internal class SJF
    {

        public static SchedulingResult Run(List<Process> processes)
        {
            if (processes == null || processes.Count == 0)
                throw new ArgumentException("At least one process is required.");

            List<GanttSegment> ganttChart = new List<GanttSegment>();

            List<Process> remaining = new List<Process>(processes);

            int currentTime = 0;
            int totalBurstTime = 0;
            double totalWaitingTime = 0;
            double totalTurnaroundTime = 0;

            while (remaining.Count > 0)
            {

                List<Process> ready = remaining
                    .Where(p => p.ArrivalTime <= currentTime)
                    .ToList();


                if (ready.Count == 0)
                {
                    int nextArrival = remaining.Min(p => p.ArrivalTime);
                    ganttChart.Add(new GanttSegment("Idle", currentTime, nextArrival));
                    currentTime = nextArrival;
                    continue;
                }


                Process chosen = ready
                    .OrderBy(p => p.BurstTime)
                    .ThenBy(p => p.ArrivalTime)
                    .First();


                int startTime = currentTime;
                currentTime += chosen.BurstTime;

                chosen.CompletionTime = currentTime;
                chosen.TurnaroundTime = chosen.CompletionTime - chosen.ArrivalTime;
                chosen.WaitingTime = chosen.TurnaroundTime - chosen.BurstTime;

                ganttChart.Add(new GanttSegment(chosen.ProcessID, startTime, currentTime));

                totalBurstTime += chosen.BurstTime;
                totalTurnaroundTime += chosen.TurnaroundTime;
                totalWaitingTime += chosen.WaitingTime;

                remaining.Remove(chosen);
            }

            double averageTurnaroundTime = totalTurnaroundTime / processes.Count;
            double averageWaitingTime = totalWaitingTime / processes.Count;
            double cpuUtilization = (double)totalBurstTime / currentTime * 100;

            return new SchedulingResult(
                processes,
                ganttChart,
                averageTurnaroundTime,
                averageWaitingTime,
                cpuUtilization
            );
        }
    }
}