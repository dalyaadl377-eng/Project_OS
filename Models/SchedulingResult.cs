using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OS.Models
{
    internal class SchedulingResult
    {
        private List<Process> processes = new List<Process>();
        private List<GanttSegment> ganttChart = new List<GanttSegment> ();
        private double averageTurnaroundTime;
        private double averageWaitingTime;
        private double cpuUtilization;
        public SchedulingResult()
        {
            processes = new List<Process>();
            ganttChart = new List<GanttSegment>();
            averageTurnaroundTime = 0;
            averageWaitingTime = 0;
            cpuUtilization = 0;
        }
        public SchedulingResult(List<Process> processes, List<GanttSegment> ganttChart, double averageTurnaroundTime, double averageWaitingTime,  double cpuUtilization)
        {
            Processes = processes;
            GanttChart = ganttChart;
            AverageTurnaroundTime = averageTurnaroundTime;
            AverageWaitingTime = averageWaitingTime;
            CPUUtilization = cpuUtilization;
        }
        public List<Process> Processes
        {
            get { return processes; }
            set
            {
                if (value != null)
                    processes = value;
                else
                    Console.WriteLine("Processes list cannot be null!");
            }
        }

        public List<GanttSegment> GanttChart
        {
            get { return ganttChart; }
            set
            {
                if (value != null)
                    ganttChart = value;
                else
                    Console.WriteLine("Gantt Chart cannot be null!");
            }
        }

        public double AverageTurnaroundTime
        {
            get { return averageTurnaroundTime; }
            set
            {
                if (value >= 0)
                    averageTurnaroundTime = value;
                else
                    Console.WriteLine("Average Turnaround Time cannot be negative!");
            }
        }

        public double AverageWaitingTime
        {
            get { return averageWaitingTime; }
            set
            {
                if (value >= 0)
                    averageWaitingTime = value;
                else
                    Console.WriteLine("Average Waiting Time cannot be negative!");
            }
        }

        public double CPUUtilization
        {
            get { return cpuUtilization; }
            set
            {
                if (value >= 0 && value <= 100)
                    cpuUtilization = value;
                else
                    Console.WriteLine("CPU Utilization must be between 0 and 100!");
            }
        }
    }
}
