// <copyright file="FakeTrustListFetcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A publisher of trusted lists that serves what the test sets, or fails.</summary>
public sealed class FakeTrustListFetcher : ITrustListFetcher
{
    private readonly Dictionary<string, IReadOnlyList<TrustListCertificate>> _lists = [with(StringComparer.Ordinal)];

    /// <summary>Sets the certificates a list serves; a list that is not set fails.</summary>
    /// <param name="source">The list.</param>
    /// <param name="certificates">The certificates, DER encoded.</param>
    public void Serve(string source, params byte[][] certificates) =>
        _lists[source] = [.. certificates.Select(c => new TrustListCertificate(c, "http://uri.etsi.org/TrstSvc/Svctype/CA/QC", "Test provider"))];

    /// <summary>Makes a list fail.</summary>
    /// <param name="source">The list.</param>
    public void Fail(string source) => _ = _lists.Remove(source);

    /// <inheritdoc/>
    public Task<IReadOnlyList<TrustListCertificate>> FetchAsync(string source, CancellationToken cancellationToken) =>
        _lists.TryGetValue(source, out var list)
            ? Task.FromResult(list)
            : throw new UpstreamFailureException("signature_trust_list_unreachable", $"The \"{source}\" list is down.");
}
