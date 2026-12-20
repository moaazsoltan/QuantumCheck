namespace QuantumCheck.Scanner.Exceptions;

public class TlsHandshakeException : ScanFailedException
{
    public TlsHandshakeException(string message, string key, Exception innertException) : base(message, key, innertException)
    {
        
    }
}