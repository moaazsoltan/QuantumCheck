namespace QuantumCheck.Scanner.Exceptions;

public class TlsHandshakeException : ScanFailedException
{
    public TlsHandshakeException(string host, Exception innerException)
        : base($"TLS handshake with {host} failed.", host, innerException)
    {
    }
}