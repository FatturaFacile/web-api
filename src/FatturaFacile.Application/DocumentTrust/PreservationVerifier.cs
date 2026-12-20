// <copyright file="PreservationVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Checks that a closed package is intact: its manifest still matches its hash and its documents, and every file of the vault still has the hash that was sealed.</summary>
/// <param name="items">The documents.</param>
/// <param name="verifications">The integrity checks.</param>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class PreservationVerifier(
    IRepository<PreservationItem> items,
    IRepository<PreservationVerification> verifications,
    IDmsVault vault,
    ITenantProvider tenant,
    IDateTimeProvider clock)
{
    /// <summary>Reads the files of a package and compares them with the seal.</summary>
    /// <param name="package">The closed package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was found.</returns>
    public Task<PreservationInspection> InspectAsync(PreservationPackage package, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        return InspectCoreAsync(package, cancellationToken);
    }

    /// <summary>Adds the record of a check; the caller saves.</summary>
    /// <param name="package">The package.</param>
    /// <param name="inspection">What was found.</param>
    /// <param name="trigger">What started the check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    public Task<PreservationVerification> RecordAsync(PreservationPackage package, PreservationInspection inspection, string trigger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(inspection);
        return RecordCoreAsync(package, inspection, trigger, cancellationToken);
    }

    private static bool ManifestMatches(PreservationPackage package, IReadOnlyList<PreservationItem> rows)
    {
        if (string.IsNullOrEmpty(package.ManifestJson) || !string.Equals(PreservationManifest.HashOf(package.ManifestJson), package.PackageHash, StringComparison.Ordinal))
        {
            return false;
        }

        var manifest = PreservationJson.ReadManifest(package.ManifestJson);
        return manifest?.Items.SequenceEqual(PreservationManifest.Entries(rows)) == true;
    }

    private async Task<PreservationInspection> InspectCoreAsync(PreservationPackage package, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var packageId = package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var failures = new List<PreservationFailureDto>();
        var manifestOk = ManifestMatches(package, rows);
        if (!manifestOk)
        {
            failures.Add(new PreservationFailureDto(Sequence: null, FileName: null, PreservationFailureReasons.ManifestMismatch));
        }

        var files = new List<PreservationInspectedFile>(rows.Count);
        foreach (var row in rows)
        {
            var content = await vault.ReadAsync(tenantId, row.StoragePath, cancellationToken).ConfigureAwait(false);
            if (content is null)
            {
                failures.Add(new PreservationFailureDto(row.Sequence, row.FileName, PreservationFailureReasons.Missing));
            }
            else if (!string.Equals(Convert.ToHexStringLower(SHA256.HashData(content)), row.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                failures.Add(new PreservationFailureDto(row.Sequence, row.FileName, PreservationFailureReasons.HashMismatch));
            }
            else
            {
                files.Add(new PreservationInspectedFile(row, content));
            }
        }

        return new PreservationInspection(manifestOk, rows.Count, failures, files);
    }

    private async Task<PreservationVerification> RecordCoreAsync(PreservationPackage package, PreservationInspection inspection, string trigger, CancellationToken cancellationToken)
    {
        var verification = new PreservationVerification
        {
            PackageId = package.Id,
            Result = inspection.IsIntact ? PreservationVerificationResults.Passed : PreservationVerificationResults.Failed,
            Trigger = trigger,
            ManifestOk = inspection.ManifestOk,
            CheckedItems = inspection.CheckedItems,
            FailedItems = inspection.Failures.Count(f => f.Sequence is not null),
            FailuresJson = PreservationJson.Write(inspection.Failures),
            VerifiedAt = clock.UtcNow,
        };
        await verifications.AddAsync(verification, cancellationToken).ConfigureAwait(false);
        return verification;
    }
}
