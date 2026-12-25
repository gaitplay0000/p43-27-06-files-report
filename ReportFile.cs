static class ReportFile
{
    public static List<string> Build(string[] lines)
    {
        List<string> report = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            try
            {
                report.Add(RowFormatter.FormatRow(lines[i]));
            }
            catch (FormatException e)
            {
                report.Add($"Строка {i + 1}: {e.Message}");
            }
        }

        return report;
    }

    public static bool Save(string path, List<string> report)
    {
        try
        {
            File.WriteAllLines(path, report);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }
}