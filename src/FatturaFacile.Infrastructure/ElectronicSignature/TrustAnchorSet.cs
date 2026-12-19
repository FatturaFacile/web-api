// <copyright file="TrustAnchorSet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>The trust anchors of one validation: decides whether the chain of a signer certificate ends at one of them, and describes the signer.</summary>
public sealed class TrustAnchorSet : IDisposable
{
    private readonly Dictionary<string, X509Certificate2> _anchors = [with(StringComparer.Ordinal)];

    /// <summary>Initializes a new instance of the <see cref="TrustAnchorSet"/> class.</summary>
    /// <param name="anchors">The certificates, DER encoded; the ones that cannot be read are ignored.</param>
    public TrustAnchorSet(IEnumerable<byte[]> anchors)
    {
        ArgumentNullException.ThrowIfNull(anchors);
        foreach (var der in anchors)
        {
            try
            {
                var certificate = X509CertificateLoader.LoadCertificate(der);
                if (!_anchors.TryAdd(Thumbprint(certificate), certificate))
                {
                    certificate.Dispose();
                }
            }
            catch (CryptographicException)
            {
                // A certificate that cannot be read is not an anchor.
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        foreach (var certificate in _anchors.Values)
        {
            certificate.Dispose();
        }

        _anchors.Clear();
    }

    /// <summary>Describes a signer and decides whether it is trusted.</summary>
    /// <param name="signer">The signer certificate, if the signature carries one.</param>
    /// <param name="extra">The other certificates the signature carries (the intermediate authorities).</param>
    /// <param name="signingTime">The time the signature states, if any.</param>
    /// <param name="now">The current time.</param>
    /// <param name="integrity">The integrity, see <see cref="SignatureIntegrity"/>.</param>
    /// <param name="message">What is wrong with the integrity.</param>
    /// <returns>The signature.</returns>
    public InspectedSignature Describe(X509Certificate2? signer, X509Certificate2Collection extra, DateTime? signingTime, DateTime now, string integrity, string? message)
    {
        ArgumentNullException.ThrowIfNull(extra);
        ArgumentNullException.ThrowIfNull(integrity);
        if (signer is null)
        {
            return new InspectedSignature(Subject: null, Issuer: null, SerialNumber: null, Thumbprint: null, NotBefore: null, NotAfter: null, signingTime, integrity, message ?? "The signature carries no signer certificate.", TrustedBy: null, CertificateValidAtSigning: false);
        }

        var at = signingTime ?? now;
        var notBefore = signer.NotBefore.ToUniversalTime();
        var notAfter = signer.NotAfter.ToUniversalTime();
        return new InspectedSignature(
            signer.Subject,
            signer.Issuer,
            signer.SerialNumber,
            Thumbprint(signer),
            notBefore,
            notAfter,
            signingTime,
            integrity,
            message,
            TrustedBy(signer, extra, at),
            at >= notBefore && at <= notAfter);
    }

    private static string Thumbprint(X509Certificate2 certificate) => Convert.ToHexStringLower(certificate.GetCertHash(HashAlgorithmName.SHA256));

    private string? TrustedBy(X509Certificate2 signer, X509Certificate2Collection extra, DateTime at)
    {
        if (_anchors.Count == 0)
        {
            return null;
        }

        using var chain = new X509Chain();
        chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
        chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        chain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority | X509VerificationFlags.IgnoreNotTimeValid | X509VerificationFlags.IgnoreNotTimeNested;
        chain.ChainPolicy.VerificationTime = at.Kind == DateTimeKind.Utc ? at.ToLocalTime() : at;
        foreach (var anchor in _anchors.Values)
        {
            _ = chain.ChainPolicy.CustomTrustStore.Add(anchor);
        }

        chain.ChainPolicy.ExtraStore.AddRange(extra);
        _ = chain.Build(signer);
        foreach (var element in chain.ChainElements)
        {
            if (_anchors.TryGetValue(Thumbprint(element.Certificate), out var anchor))
            {
                return anchor.Subject;
            }
        }

        return null;
    }
}
