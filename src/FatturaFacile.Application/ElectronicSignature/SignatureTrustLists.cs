// <copyright file="SignatureTrustLists.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The trusted lists of the validator (Laravel "TrustListService"): reads their state, replaces the trust anchors of a list with what the
/// publisher serves and hands the valid anchors to the validator. A list that cannot be read keeps the anchors of the previous
/// synchronisation and records the failure.
/// </summary>
/// <param name="lists">The state of the lists.</param>
/// <param name="anchors">The trust anchors.</param>
/// <param name="fetcher">The publisher of the lists.</param>
/// <param name="clock">The clock.</param>
public sealed class SignatureTrustLists(
    IRepository<SignatureTrustList> lists,
    IRepository<SignatureTrustAnchor> anchors,
    ITrustListFetcher fetcher,
    TimeProvider clock)
{
    private const int MaxMessage = 500;

    /// <summary>Reads the state of every list, the ones that were never read included.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    public async Task<SignatureTrustListsDto> StatusAsync(CancellationToken cancellationToken)
    {
        var rows = await lists.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var sources = new List<SignatureTrustSourceDto>();
        foreach (var source in SignatureTrustSources.All)
        {
            var row = rows.FirstOrDefault(r => string.Equals(r.Source, source, StringComparison.Ordinal));
            sources.Add(new SignatureTrustSourceDto
            {
                Source = source,
                LastSyncedAt = row?.LastSyncedAt,
                LastStatus = row?.LastStatus,
                LastMessage = row?.LastMessage,
                AnchorCount = await anchors.CountAsync(a => a.Source == source, cancellationToken).ConfigureAwait(false),
            });
        }

        return new SignatureTrustListsDto { Sources = sources, TotalAnchors = sources.Sum(s => s.AnchorCount) };
    }

    /// <summary>Reads the lists again; the caller saves.</summary>
    /// <param name="sources">The lists to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many lists were read and how many failed.</returns>
    public Task<SignatureTrustSyncResult> SyncAsync(IReadOnlyCollection<string> sources, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sources);
        return SyncCoreAsync(sources, cancellationToken);
    }

    /// <summary>Lists the certificates of the anchors that are valid now.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificates, DER encoded.</returns>
    public async Task<IReadOnlyList<byte[]>> ValidAnchorsAsync(CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var rows = await anchors.ListAsync(a => a.NotAfter == null || a.NotAfter >= now, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(a => Convert.FromBase64String(a.CertificateBase64))];
    }

    private static SignatureTrustAnchor? Describe(string source, TrustListCertificate certificate, DateTime now)
    {
        try
        {
            using var parsed = X509CertificateLoader.LoadCertificate(certificate.Der.Span);
            return new SignatureTrustAnchor
            {
                Source = source,
                Thumbprint = Convert.ToHexStringLower(SHA256.HashData(certificate.Der.Span)),
                Subject = Truncate(parsed.Subject, 500),
                ServiceType = certificate.ServiceType is { } type ? Truncate(type, 200) : null,
                ProviderName = certificate.ProviderName is { } name ? Truncate(name, 300) : null,
                CertificateBase64 = Convert.ToBase64String(certificate.Der.Span),
                NotBefore = parsed.NotBefore.ToUniversalTime(),
                NotAfter = parsed.NotAfter.ToUniversalTime(),
                SyncedAt = now,
            };
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    private static string Truncate(string text, int length) => text.Length > length ? text[..length] : text;

    private async Task<SignatureTrustSyncResult> SyncCoreAsync(IReadOnlyCollection<string> sources, CancellationToken cancellationToken)
    {
        var synced = 0;
        var failed = 0;
        foreach (var source in sources)
        {
            var row = (await lists.ListAsync(l => l.Source == source, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            var isNew = row is null;
            row ??= new SignatureTrustList { Source = source };
            var now = clock.GetUtcNow().UtcDateTime;
            row.LastSyncedAt = now;
            try
            {
                var certificates = await fetcher.FetchAsync(source, cancellationToken).ConfigureAwait(false);
                row.AnchorCount = await ReplaceAsync(source, certificates, now, cancellationToken).ConfigureAwait(false);
                row.LastStatus = SignatureTrustList.Ok;
                row.LastMessage = string.Create(CultureInfo.InvariantCulture, $"{row.AnchorCount} trust anchors.");
                synced++;
            }
            catch (UpstreamFailureException exception)
            {
                row.LastStatus = SignatureTrustList.Failed;
                row.LastMessage = Truncate(exception.Message, MaxMessage);
                failed++;
            }

            if (isNew)
            {
                await lists.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                lists.Update(row);
            }
        }

        return new SignatureTrustSyncResult(synced, failed);
    }

    private async Task<int> ReplaceAsync(string source, IReadOnlyList<TrustListCertificate> certificates, DateTime now, CancellationToken cancellationToken)
    {
        var fresh = certificates
            .Select(c => Describe(source, c, now))
            .OfType<SignatureTrustAnchor>()
            .GroupBy(a => a.Thumbprint, StringComparer.Ordinal)
            .Select(g => g.First())
            .ToDictionary(a => a.Thumbprint, StringComparer.Ordinal);
        var total = fresh.Count;
        foreach (var existing in await anchors.ListAsync(a => a.Source == source, cancellationToken).ConfigureAwait(false))
        {
            if (fresh.Remove(existing.Thumbprint, out var current))
            {
                existing.Subject = current.Subject;
                existing.ServiceType = current.ServiceType;
                existing.ProviderName = current.ProviderName;
                existing.NotBefore = current.NotBefore;
                existing.NotAfter = current.NotAfter;
                existing.SyncedAt = now;
                anchors.Update(existing);
            }
            else
            {
                anchors.Remove(existing);
            }
        }

        foreach (var anchor in fresh.Values)
        {
            await anchors.AddAsync(anchor, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }
}
