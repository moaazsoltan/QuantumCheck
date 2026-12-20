namespace QuantumCheck.Scanner.Exceptions;

public class ScanFailedException : Exception
{
    public string Key { get;  }
    
    public ScanFailedException (string message, string key, Exception innertException)
        : base (message, innertException)
    {
        this.Key = key;
    }
}