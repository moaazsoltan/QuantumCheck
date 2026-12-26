using QuantumCheck.Models;
using QuantumCheck.Scanner;
using QuantumCheck.Scanner.Exceptions;

const string host = "this-site-does-not-exist.invalid";
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
IHandshakeScanner scanner = new OpenSslScanner();

try
{
    var facts = await scanner.ScanAsync(new ScanRequest(host), cts.Token);
    Console.WriteLine(facts);
}
catch (ScanFailedException ex)
{
    Console.WriteLine(ex.Message);
}