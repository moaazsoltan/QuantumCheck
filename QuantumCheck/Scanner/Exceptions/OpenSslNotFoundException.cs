namespace QuantumCheck.Scanner.Exceptions;

public class OpenSslNotFoundException : Exception
{
    public string OpenSslPath { get; }

    public OpenSslNotFoundException(string openSslPath, Exception innerException)
        : base($"OpenSSL could not be started at '{openSslPath}'. Check the path.", innerException)
    {
        OpenSslPath = openSslPath;
    }
}
