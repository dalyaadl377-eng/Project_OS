using System;
using System.Collections.Generic;
using Project_OS.Models;

namespace Project_OS.Algorithms
{
    internal class RoundRobin
    {
        public static SchedulingResult Run(List<Process> processes, int timeQuantum)
        {
            if (processes == null)
                throw new ArgumentNullException(nameof(processes));

            if (timeQuantum <= 0)
                throw new ArgumentException(
                    "Time Quantum must be greater than zero!");

            List<GanttSegment> ganttChart =
                new List<GanttSegment>();

            if (processes.Count == 0)
            {
                return new SchedulingResult(
                    processes, ganttChart, 0, 0, 0);
            }

            // Sort processes by Arrival Time
            List<Process> orderedProcesses = processes
                .OrderBy(p => p.ArrivalTime)
                .ToList();

            // Store remaining Burst Time for each process
            int[] remainingBurst = orderedProcesses
                .Select(p => p.BurstTime)
                .ToArray();

            Queue<int> readyQueue = new Queue<int>();

            int currentTime = 0;
            int nextProcess = 0;
            int completedProcesses = 0;
            int totalBurstTime = 0;

            foreach (Process p in orderedProcesses)
            {
                totalBurstTime += p.BurstTime;
            }

            // Add processes that have arrived
            while (completedProcesses < orderedProcesses.Count)
            {
                while (nextProcess < orderedProcesses.Count &&
                       orderedProcesses[nextProcess].ArrivalTime <= currentTime)
                {
                    readyQueue.Enqueue(nextProcess);
                    nextProcess++;
                }

                // CPU is idle if the ready queue is empty
                if (readyQueue.Count == 0)
                {
                    int nextArrival =
                        orderedProcesses[nextProcess].ArrivalTime;

                    ganttChart.Add(new GanttSegment(
                        "Idle", currentTime, nextArrival));

                    currentTime = nextArrival;
                    continue;
                }

                // Get the first process from the queue
                int index = readyQueue.Dequeue();

                Process currentProcess = orderedProcesses[index];

                // Execute for Time Quantum or until completion
                int executionTime = Math.Min(
                    timeQuantum, remainingBurst[index]);

                int startTime = currentTime;
                int endTime = currentTime + executionTime;

                ganttChart.Add(new GanttSegment(
                    currentProcess.ProcessID,
                    startTime,
                    endTime));

                currentTime = endTime;
                remainingBurst[index] -= executionTime;

                // Add newly arrived processes to the queue
                while (nextProcess < orderedProcesses.Count &&
                       orderedProcesses[nextProcess].ArrivalTime <= currentTime)
                {
                    readyQueue.Enqueue(nextProcess);
                    nextProcess++;
                }

                // Check whether the process has finished
                if (remainingBurst[index] == 0)
                {
                    currentProcess.CompletionTime = currentTime;

                    currentProcess.TurnaroundTime =
                        currentProcess.CompletionTime -
                        currentProcess.ArrivalTime;

                    currentProcess.WaitingTime =
                        currentProcess.TurnaroundTime -
                        currentProcess.BurstTime;

                    completedProcesses++;
                }
                else
                {
                    // Put unfinished process at the end of the queue
                    readyQueue.Enqueue(index);
                }
            }

            // Calculate average times
            double totalTurnaroundTime = 0;
            double totalWaitingTime = 0;

            foreach (Process p in orderedProcesses)
            {
                totalTurnaroundTime += p.TurnaroundTime;
                totalWaitingTime += p.WaitingTime;
            }

            double averageTurnaroundTime =
                totalTurnaroundTime / orderedProcesses.Count;

            double averageWaitingTime =
                totalWaitingTime / orderedProcesses.Count;

            // Calculate CPU Utilization
            double cpuUtilization =
                currentTime > 0
                ? (double)totalBurstTime / currentTime * 100
                : 0;

            return new SchedulingResult(
                processes,
                ganttChart,
                averageTurnaroundTime,
                averageWaitingTime,
                cpuUtilization);
        }

    }
}
