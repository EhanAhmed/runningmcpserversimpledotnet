
using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class EchoTools
{
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo(
        [Description("Message to echo")] string message)
        => $"Hello from .NET: {message}";

    [McpServerTool, Description("Returns the message reversed.")]
    public static string ReverseEcho(
        [Description("Message to reverse")] string message)
        => new string(message.Reverse().ToArray());
}
