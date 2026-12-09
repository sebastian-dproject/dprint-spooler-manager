using System;
using System.Collections.Generic;
using System.Management;

namespace DPrintSpoolerManager;

public static class PrintQueueService
{
    // =========================
    // READ ALL PRINT JOBS
    // =========================

    public static List<PrintJob> ReadPrintJobs()
    {
        var jobs = new List<PrintJob>();

        using var searcher = new ManagementObjectSearcher(
            "SELECT Name, Document, Owner, JobStatus, StatusMask, " +
            "TotalPages, PagesPrinted, TimeSubmitted " +
            "FROM Win32_PrintJob");

        using var results = searcher.Get();

        foreach (ManagementObject item in results)
        {
            try
            {
                string name = GetString(item, "Name");

                int separator = name.LastIndexOf(',');

                string printer = separator >= 0
                    ? name.Substring(0, separator).Trim()
                    : name;

                string time = GetString(item, "TimeSubmitted");

                string submitted = "N/A";

                if (!string.IsNullOrWhiteSpace(time))
                {
                    try
                    {
                        submitted =
                            ManagementDateTimeConverter
                                .ToDateTime(time)
                                .ToString("dd/MM/yyyy HH:mm");
                    }
                    catch { }
                }

                int total = GetInt(item, "TotalPages");
                int printed = GetInt(item, "PagesPrinted");

                jobs.Add(new PrintJob
                {
                    Printer = printer,
                    WmiName = name,
                    Document = GetString(item, "Document"),
                    User = GetString(item, "Owner"),
                    Status = GetJobStatus(item),
                    Pages = total > 0
                        ? $"{printed}/{total}"
                        : "N/A",
                    Submitted = submitted
                });
            }
            finally
            {
                item.Dispose();
            }
        }

        return jobs;
    }

    private static string GetString(
        ManagementBaseObject item, string property)
    {
        return item[property]?.ToString() ?? "";
    }

    private static int GetInt(
        ManagementBaseObject item, string property)
    {
        try
        {
            return Convert.ToInt32(item[property] ?? 0);
        }
        catch
        {
            return 0;
        }
    }

    private static string GetJobStatus(ManagementObject item)
    {
        uint statusMask = GetUInt32(item, "StatusMask");

        // StatusMask is a bit field. Check exceptional states before normal
        // progress states because more than one bit can be set at once.
        if ((statusMask & 2) != 0) return "Error";
        if ((statusMask & 1024) != 0) return "User Intervention";
        if ((statusMask & 32) != 0) return "Offline";
        if ((statusMask & 64) != 0) return "Paper Out";
        if ((statusMask & 512) != 0) return "Blocked";
        if ((statusMask & 1) != 0) return "Paused";
        if ((statusMask & 4) != 0) return "Deleting";
        if ((statusMask & 2048) != 0) return "Restarting";
        if ((statusMask & 16) != 0) return "Printing";
        if ((statusMask & 8) != 0) return "Spooling";
        if ((statusMask & 128) != 0) return "Printed";
        if ((statusMask & 256) != 0) return "Deleted";

        // JobStatus is a free-form string. Status is the WMI object's
        // operational health and is not a substitute for the job state.
        string jobStatus = GetString(item, "JobStatus");

        return string.IsNullOrWhiteSpace(jobStatus)
            ? "Pending"
            : jobStatus;
    }

    private static uint GetUInt32(
        ManagementBaseObject item, string property)
    {
        try
        {
            return Convert.ToUInt32(item[property] ?? 0);
        }
        catch
        {
            return 0;
        }
    }

    // =========================
    // DELETE ONE SELECTED JOB
    // =========================

    public static bool ClearJob(string wmiName)
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT * FROM Win32_PrintJob");

        using var results = searcher.Get();

        foreach (ManagementObject item in results)
        {
            using (item)
            {
                string currentName = GetString(item, "Name");

                if (!string.Equals(
                    currentName,
                    wmiName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                item.Delete();
                return true;
            }
        }

        return false;
    }

    // =========================
    // CLEAR ALL QUEUES
    // =========================

    public static int ClearJobs()
    {
        int removed = 0;

        using var searcher = new ManagementObjectSearcher(
            "SELECT * FROM Win32_PrintJob");

        using var results = searcher.Get();

        foreach (ManagementObject item in results)
        {
            using (item)
            {
                item.Delete();
                removed++;
            }
        }

        return removed;
    }
}
