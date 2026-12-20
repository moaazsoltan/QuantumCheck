using QuantumCheck.Models;

namespace QuantumCheck.Scanner;

public interface IHandshakeScanner
{
    Task<ScanFacts> ScanAsync(ScanRequest request, CancellationToken cancellationToken = default);
}