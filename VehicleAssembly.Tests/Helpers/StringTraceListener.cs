using System.Diagnostics;
using System.Text;

namespace VehicleAssembly.Tests.Helpers;

public class StringTraceListener : TraceListener
{
    private readonly StringBuilder _stringBuilder = new();

    public override void Write(string? message)
    {
        _stringBuilder.Append(message);
    }

    public override void WriteLine(string? message)
    {
        _stringBuilder.AppendLine(message);
    }

    public override string ToString()
    {
        return _stringBuilder.ToString();
    }
}
