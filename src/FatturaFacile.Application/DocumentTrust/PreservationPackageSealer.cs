// <copyright file="PreservationPackageSealer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Closes and seals a package: the manifest lists every document with its hash, the SHA-256 of the manifest seals the package, the retention
/// of the class starts (the years of the settings, or the default) and the time stamp authority of the company, when it has one, stamps the hash.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="policy">The retention policy.</param>
/// <param name="store">The settings store.</param>
/// <param name="timestamper">The time stamp client.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one sealer, injected.")]
public sealed partial class PreservationPackageSealer(
    IRepository<PreservationPackage> packages,
    PreservationRetentionPolicy policy,
    PreservationSettingsStore store,
    IPreservationTimestamper timestamper,
    ISecretProtector secrets,
    TrustAudit audit,
    IDateTimeProvider clock,
    ILogger<PreservationPackageSealer> logger)
{
    /// <summary>Seals a package; the caller saves the changes.</summary>
    /// <param name="package">The open package.</param>
    /// <param name="rows">The documents of the package.</param>
    /// <param name="userId">Who closes the package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SealAsync(PreservationPackage package, IReadOnlyList<PreservationItem> rows, Guid userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(rows);
        return SealCoreAsync(package, rows, userId, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The time stamp of the preservation package {PackageId} failed; the package is sealed without it.")]
    private static partial void LogTimestampFailed(ILogger logger, Guid packageId, Exception exception);

    private async Task SealCoreAsync(PreservationPackage package, IReadOnlyList<PreservationItem> rows, Guid userId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var term = await policy.TermAsync(package.DocumentClass, cancellationToken).ConfigureAwait(false);
        package.ManifestJson = PreservationManifest.Build(package, rows);
        package.PackageHash = PreservationManifest.HashOf(package.ManifestJson);
        package.ItemsCount = rows.Count;
        package.TotalBytes = rows.Sum(i => i.SizeBytes);
        package.Status = PreservationPackageStatuses.Closed;
        package.ClosedAt = now;
        package.ClosedBy = userId;
        package.RetentionYears = term.Years;
        package.RetentionSource = term.Source;
        package.RetentionUntil = PreservationRetention.Until(package.PeriodTo, DateOnly.FromDateTime(now), term.Years);
        await StampAsync(package, cancellationToken).ConfigureAwait(false);
        packages.Update(package);
        await audit.AppendPackageAsync(
            TrustAudit.PackageClosed,
            package,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationPackageStatuses.Open },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["status"] = package.Status,
                ["items"] = package.ItemsCount,
                ["package_hash"] = package.PackageHash,
                ["retention_years"] = package.RetentionYears,
                ["retention_until"] = package.RetentionUntil.Value.ToString("O", CultureInfo.InvariantCulture),
                ["timestamped"] = package.TimestampedAt is not null,
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task StampAsync(PreservationPackage package, CancellationToken cancellationToken)
    {
        var setting = await store.FindAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(setting?.TsaUrl))
        {
            return;
        }

        try
        {
            var authority = new PreservationTimestampAuthority(setting.TsaUrl, Reveal(setting.TsaUsername), Reveal(setting.TsaPassword));
            var receipt = await timestamper.StampAsync(package.PackageHash!, authority, cancellationToken).ConfigureAwait(false);
            package.TimestampToken = receipt.Token;
            package.TimestampedAt = receipt.StampedAt;
            package.TimestampProvider = string.IsNullOrWhiteSpace(setting.TsaProviderName) ? new Uri(setting.TsaUrl).Host : setting.TsaProviderName;
            package.TimestampQualified = setting.TsaDeclaredQualified;
        }
        catch (PreservationTimestampException exception)
        {
            LogTimestampFailed(logger, package.Id, exception);
        }
    }

    private string? Reveal(string? value) => string.IsNullOrEmpty(value) ? null : secrets.Unprotect(value);
}
