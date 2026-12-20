namespace QuantumCheck.Models;

public record ScanFacts(
    string Host,
    DateTimeOffset ScannedAt,
    string? TlsVersion = null,                    // "Tls13"
    string? KeyExchange = null,                   // "X25519MLKEM768"
    string? CertificateKeyAlgorithm = null,       // the site's own key: "ECDSA"
    string? CertificateSignatureAlgorithm = null, // how the CA signed it: "sha256ECDSA"
    string? Error = null);                        // why the scan failed, if it did