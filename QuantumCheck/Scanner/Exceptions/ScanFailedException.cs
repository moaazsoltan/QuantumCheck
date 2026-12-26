namespace QuantumCheck.Scanner.Exceptions;

public class ScanFailedException : Exception
{
    public string Host { get; }
    
    public ScanFailedException(string message, string host, Exception innerException)
        : base(message, innerException)
    {
        Host = host;
    }
}