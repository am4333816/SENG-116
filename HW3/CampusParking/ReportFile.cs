using System.Collections.Generic;
using System.IO;

namespace CampusParking;

public static class ReportFile
{
    public static void Write(string path, IEnumerable<IReportLine> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(lines);

        using StreamWriter writer = new StreamWriter(path, false);

        foreach (IReportLine line in lines)
        {
            writer.WriteLine(line.Describe());
        }
    }
}