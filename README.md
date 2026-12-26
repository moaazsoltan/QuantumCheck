# QuantumCheck

Checks how ready a website is for post-quantum cryptography.

## Status

Early work in progress.

- [x] Read TLS version, key exchange and certificate algorithms
- [x] Readable errors for scan failures
- [ ] Grade sites from A to F
- [ ] Check JWT signing algorithms
- [ ] Web page

## Requirements

- .NET 11 SDK
- OpenSSL 3.5 or later

## Run

1. Set `OpenSslPath` in `QuantumCheck/Scanner/OpenSslScanner.cs`.
2. Set `host` in `QuantumCheck/Program.cs`.
3. Run `dotnet run --project QuantumCheck`.
