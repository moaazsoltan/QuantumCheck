namespace QuantumCheck.Scanner.Exceptions;

public class HostNotFoundException : ScanFailedException
{
    public HostNotFoundException(string host, Exception innerException)
        : base($"Host '{host}' could not be found.", host, innerException)
    {
    }
}