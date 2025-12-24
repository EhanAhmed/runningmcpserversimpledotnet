
using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class MathTools
{
    [McpServerTool, Description("Adds two numbers and returns the sum.")]
    public static int Sum(
        [Description("First number")] int a,
        [Description("Second number")] int b)
    {
        return a + b;
    }
     [McpServerTool, Description("Multiplies two numbers and returns the product.")]
    public static int Multiply(
        [Description("First number")] int a,
        [Description("Second number")] int b)
    {
        return a * b;
    }
}



