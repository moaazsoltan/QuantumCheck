using System.Diagnostics;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using QuantumCheck.Models;
using QuantumCheck.Scanner.Exceptions;

namespace QuantumCheck.Scanner;

public class OpenSslScanner : IHandshakeScanner
{
    private const string OpenSslPath = @"E:\Program Files\Git\ucrt64\bin\openssl.exe";

    // The one public method: the contract from IHandshakeScanner.
    public async Task<ScanFacts> ScanAsync(ScanRequest request, CancellationToken cancellationToken = default)
    {
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(request.Host, request.Port, cancellationToken);

        using var tls = new SslStream(tcp.GetStream());
        await tls.AuthenticateAsClientAsync(request.Host);

        using var cert = new X509Certificate2(tls.RemoteCertificate!);

        return new ScanFacts(
            request.Host,
            DateTimeOffset.UtcNow,
            TlsVersion: tls.SslProtocol.ToString(),
            KeyExchange: GetKeyExchange(request.Host, request.Port),
            CertificateKeyAlgorithm: cert.PublicKey.Oid.FriendlyName,
            CertificateSignatureAlgorithm: cert.SignatureAlgorithm.FriendlyName);
    }

    // Everything below is private: only this class knows about OpenSSL.
    private static string? GetKeyExchange(string host, int port)
    {
        try
        {
            var output = RunOpenSsl("s_client", "-connect", $"{host}:{port}");

            foreach (var line in output.Split('\n'))
            {
                var text = line.Trim();

                if (text.StartsWith("Negotiated TLS1.3 group:"))
                    return text.Split(":")[1].Trim();

                if (text.Contains("Temp Key:"))
                    return text.Split(":")[1].Split(",")[0].Trim();
            }

            return null;
        }
        catch (Exception e)
        {
            throw new ScanFailedException("tomato.");
        }
    }

    private static string RunOpenSsl(params string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = OpenSslPath,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };
        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        using var process = Process.Start(psi)!;
        process.StandardInput.Close();
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return output;
    }
}