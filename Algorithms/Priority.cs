using System;
using System.Collections.Generic;
using System.Linq;
using Project_OS.Models;

namespace Project_OS.Algorithms
{
    internal class PriorityNonPreemptive
    {
        public static SchedulingResult Run(List<Process> processes)
        {
            List<GanttSegment> ganttChart = new List<GanttSegment>();

            bool[] completed = new bool[processes.Count];

            int currentTime = 0;
            int completedCount = 0;
            int totalBurstTime = 0;

            double totalWaitingTime = 0;
            double totalTurnaroundTime = 0;

            foreach (Process process in processes)
            {
                totalBurstTime += process.BurstTime;
            }

            while (completedCount < processes.Count)
            {
                List<int> readyProcesses = Enumerable.Range(0, processes.Count)
                    .Where(i => !completed[i] &&
                                processes[i].ArrivalTime <= currentTime)
                    .OrderBy(i => processes[i].Priority)
                    .ThenBy(i => processes[i].ArrivalTime)
                    .ThenBy(i => i)
                    .ToList();

                if (readyProcesses.Count == 0)
                {
                    int nextArrival = Enumerable.Range(0, processes.Count)
                        .Where(i => !completed[i])
                        .Min(i => processes[i].ArrivalTime);

                    ganttChart.Add(new GanttSegment(
                        "Idle",
                        currentTime,
                        nextArrival
                    ));

                    currentTime = nextArrival;
                    continue;
                }

                int selectedIndex = readyProcesses[0];

                Process selectedProcess = processes[selectedIndex];

                int startTime = currentTime;

                currentTime += selectedProcess.BurstTime;

                selectedProcess.CompletionTime = currentTime;

                selectedProcess.TurnaroundTime =
                    selectedProcess.CompletionTime -
                    selectedProcess.ArrivalTime;

                selectedProcess.WaitingTime =
                    selectedProcess.TurnaroundTime -
                    selectedProcess.BurstTime;

                ganttChart.Add(new GanttSegment(
                    selectedProcess.ProcessID,
                    startTime,
                    currentTime
                ));

                totalWaitingTime += selectedProcess.WaitingTime;
                totalTurnaroundTime += selectedProcess.TurnaroundTime;

                completed[selectedIndex] = true;
                completedCount++;
            }

            double averageWaitingTime =
                totalWaitingTime / processes.Count;

            double averageTurnaroundTime =
                totalTurnaroundTime / processes.Count;

            double cpuUtilization =
                (double)totalBurstTime / currentTime * 100;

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