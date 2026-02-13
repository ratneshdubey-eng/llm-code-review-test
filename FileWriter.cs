using System.IO;

namespace LlmCodeReviewTest
{
    public class FileWriter
    {
        public void WriteToFile(string path, string content)
        {
            // Intentionally flawed: StreamWriter is not properly disposed,
            // causing a potential file handle leak.
            StreamWriter writer = new StreamWriter(path);
            writer.WriteLine(content);
            // Missing writer.Dispose() or using statement.
        }
    }
}
