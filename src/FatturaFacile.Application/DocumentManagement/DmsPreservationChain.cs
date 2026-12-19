// <copyright file="DmsPreservationChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The hash chain that anchors the closed preservation packages of a company: each link seals its package and the link before it.</summary>
/// <param name="links">The links.</param>
/// <param name="sources">The preservation modules that know the closed packages.</param>
/// <param name="ledger">The audit ledger.</param>
public sealed class DmsPreservationChain(
    IRepository<DmsPreservationChainLink> links,
    IEnumerable<IDmsPreservationPackageSource> sources,
    IAuditLedger ledger)
{
    /// <summary>The audit action of an anchored package.</summary>
    public const string AnchoredAction = "DMS_PRESERVATION_ANCHORED";

    /// <summary>Computes the hash of a link.</summary>
    /// <param name="sequence">The position in the chain.</param>
    /// <param name="packageId">The package.</param>
    /// <param name="packageHash">The hash of the package.</param>
    /// <param name="previousLinkHash">The hash of the link before.</param>
    /// <returns>The lowercase hexadecimal SHA-256.</returns>
    public static string ComputeHash(int sequence, Guid packageId, string packageHash, string previousLinkHash)
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"{sequence}|{packageId:D}|{packageHash}|{previousLinkHash}");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Lists the links in order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The links.</returns>
    public async Task<IReadOnlyList<DmsPreservationChainLink>> ListAsync(CancellationToken cancellationToken)
    {
        var rows = await links.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.Sequence)];
    }

    /// <summary>Anchors the closed packages that are not in the chain yet, oldest first; the caller saves.</summary>
    /// <param name="userId">Who anchors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new links; none when nothing waits.</returns>
    public async Task<IReadOnlyList<DmsPreservationChainLink>> AnchorAsync(Guid userId, CancellationToken cancellationToken)
    {
        var chain = await ListAsync(cancellationToken).ConfigureAwait(false);
        var anchored = chain.Select(l => l.PackageId).ToHashSet();
        var head = chain.Count == 0 ? DmsPreservationChainLink.GenesisHash : chain[^1].LinkHash;
        var sequence = chain.Count == 0 ? 0 : chain[^1].Sequence;
        var added = new List<DmsPreservationChainLink>();
        foreach (var package in (await ClosedAsync(cancellationToken).ConfigureAwait(false)).Where(p => !anchored.Contains(p.Id)))
        {
            sequence++;
            var link = new DmsPreservationChainLink
            {
                Sequence = sequence,
                PackageId = package.Id,
                PackageHash = package.Hash,
                PreviousLinkHash = head,
                LinkHash = ComputeHash(sequence, package.Id, package.Hash, head),
                AnchoredBy = userId,
            };
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
            await ledger.AppendAsync(
                new AppendAuditEntry(
                    DmsAudit.ModuleCode,
                    AnchoredAction,
                    nameof(DmsPreservationChainLink),
                    link.Id.ToString("D"),
                    After: new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["sequence"] = link.Sequence,
                        ["package_id"] = link.PackageId,
                        ["link_hash"] = link.LinkHash,
                    }),
                cancellationToken).ConfigureAwait(false);
            head = link.LinkHash;
            added.Add(link);
        }

        return added;
    }

    /// <summary>Checks every link, from the first, and stops at the first one that does not hold.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<DmsPreservationVerificationDto> VerifyAsync(CancellationToken cancellationToken)
    {
        var chain = await ListAsync(cancellationToken).ConfigureAwait(false);
        var closed = (await ClosedAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var previous = DmsPreservationChainLink.GenesisHash;
        var checkedLinks = 0;
        foreach (var link in chain)
        {
            var reason = Broken(link, checkedLinks + 1, previous, closed);
            if (reason is not null)
            {
                return new DmsPreservationVerificationDto { Valid = false, LinksChecked = checkedLinks + 1, BrokenAtSequence = link.Sequence, Reason = reason };
            }

            previous = link.LinkHash;
            checkedLinks++;
        }

        return new DmsPreservationVerificationDto { Valid = true, LinksChecked = checkedLinks };
    }

    /// <summary>Tells the state of the chain.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    public async Task<DmsPreservationStatusDto> StatusAsync(CancellationToken cancellationToken)
    {
        var chain = await ListAsync(cancellationToken).ConfigureAwait(false);
        var anchored = chain.Select(l => l.PackageId).ToHashSet();
        var pending = (await ClosedAsync(cancellationToken).ConfigureAwait(false)).Count(p => !anchored.Contains(p.Id));
        var verification = await VerifyAsync(cancellationToken).ConfigureAwait(false);
        var head = chain.Count == 0 ? null : chain[^1];
        return new DmsPreservationStatusDto
        {
            Links = chain.Count,
            HeadSequence = head?.Sequence ?? 0,
            HeadHash = head?.LinkHash ?? DmsPreservationChainLink.GenesisHash,
            LastAnchoredAt = head?.CreatedAt,
            PendingPackages = pending,
            IsIntact = verification.Valid,
        };
    }

    private static string? Broken(DmsPreservationChainLink link, int expectedSequence, string previous, Dictionary<Guid, DmsClosedPackage> closed)
    {
        var expected = ComputeHash(link.Sequence, link.PackageId, link.PackageHash, link.PreviousLinkHash);
        return link switch
        {
            _ when link.Sequence != expectedSequence => "sequence_gap",
            _ when !string.Equals(link.PreviousLinkHash, previous, StringComparison.Ordinal) => "previous_hash_mismatch",
            _ when !string.Equals(link.LinkHash, expected, StringComparison.Ordinal) => "link_hash_mismatch",
            _ when closed.TryGetValue(link.PackageId, out var package) && !string.Equals(package.Hash, link.PackageHash, StringComparison.Ordinal) => "package_changed",
            _ => null,
        };
    }

    private async Task<IReadOnlyList<DmsClosedPackage>> ClosedAsync(CancellationToken cancellationToken)
    {
        var all = new List<DmsClosedPackage>();
        foreach (var source in sources)
        {
            all.AddRange(await source.ListClosedAsync(cancellationToken).ConfigureAwait(false));
        }

        return [.. all.DistinctBy(p => p.Id).OrderBy(p => p.ClosedAt).ThenBy(p => p.Id)];
    }
}
