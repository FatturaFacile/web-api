// <copyright file="GetBundleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="GetBundleQuery"/>.</summary>
/// <param name="currentUser">The acting user.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="access">The caller.</param>
/// <param name="dictionaries">The dictionaries.</param>
/// <param name="manifests">The manifests.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetBundleQueryHandler(
    ICurrentUserService currentUser,
    ITenantProvider tenant,
    LocalizationAccess access,
    TranslationDictionaries dictionaries,
    IRepository<TranslationBundleManifest> manifests,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<GetBundleQuery, BundleDto>
{
    /// <inheritdoc/>
    public Task<BundleDto> Handle(GetBundleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static long? UnixTime(string? value)
    {
        long? parsed = DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date) ? date.ToUnixTimeSeconds() : null;
        return long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) ? seconds : parsed;
    }

    private async Task<BundleDto> HandleCoreAsync(GetBundleQuery request, CancellationToken cancellationToken)
    {
        var tenantId = currentUser.UserId is null ? null : tenant.TenantId;
        if (request.IncludeMetadata)
        {
            if (tenantId is null)
            {
                throw new ForbiddenAccessException();
            }

            await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        }

        if (tenantId is null)
        {
            var guest = await dictionaries.SystemAsync(request.Locale, cancellationToken).ConfigureAwait(false);
            return new BundleDto(request.Locale.Value, BundleVersions.Hash(guest), "full", FullResyncRequired: false, guest, Delta: null, Metadata: null);
        }

        var entries = await dictionaries.EffectiveAsync(request.Locale, cancellationToken).ConfigureAwait(false);
        var system = await dictionaries.SystemAsync(request.Locale, cancellationToken).ConfigureAwait(false);
        var version = BundleVersions.Hash(entries);
        var manifest = await RecordAsync(tenantId, request.Locale.Value, entries, system, version, cancellationToken).ConfigureAwait(false);
        var metadata = request.IncludeMetadata ? await MetadataAsync(entries, system, cancellationToken).ConfigureAwait(false) : null;
        if (string.IsNullOrEmpty(request.SinceVersion) && string.IsNullOrEmpty(request.SinceTimestamp))
        {
            return new BundleDto(request.Locale.Value, version, "full", FullResyncRequired: false, entries, Delta: null, metadata);
        }

        var delta = BundleDeltas.Delta(manifest, entries, request.SinceVersion?.Trim('"'), UnixTime(request.SinceTimestamp));
        return delta is null
            ? new BundleDto(request.Locale.Value, version, "full", FullResyncRequired: true, entries, Delta: null, metadata)
            : new BundleDto(request.Locale.Value, version, "delta", FullResyncRequired: false, Entries: null, delta, metadata);
    }

    private async Task<BundleManifest> RecordAsync(
        Guid? tenantId,
        string locale,
        IReadOnlyDictionary<string, string> entries,
        IReadOnlyDictionary<string, string> system,
        string version,
        CancellationToken cancellationToken)
    {
        var stored = (await manifests.ListAsync(m => m.TenantId == tenantId && m.Locale == locale, cancellationToken).ConfigureAwait(false))
            .OrderBy(m => m.Id)
            .FirstOrDefault();
        var previous = stored is null ? null : JsonSerializer.Deserialize<BundleManifest>(stored.ManifestJson);
        var manifest = BundleDeltas.Build(previous, entries, system, version, new DateTimeOffset(clock.UtcNow, TimeSpan.Zero).ToUnixTimeSeconds());
        if (ReferenceEquals(manifest, previous))
        {
            return manifest;
        }

        if (stored is null)
        {
            var created = new TranslationBundleManifest { Locale = locale, ManifestJson = JsonSerializer.Serialize(manifest) };
            created.AssignTenant(tenantId);
            await manifests.AddAsync(created, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            stored.ManifestJson = JsonSerializer.Serialize(manifest);
            manifests.Update(stored);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return manifest;
    }

    private async Task<IReadOnlyDictionary<string, BundleMetadataDto>> MetadataAsync(
        IReadOnlyDictionary<string, string> entries,
        IReadOnlyDictionary<string, string> system,
        CancellationToken cancellationToken)
    {
        var locked = await dictionaries.LockedKeysAsync(cancellationToken).ConfigureAwait(false);
        var result = new SortedDictionary<string, BundleMetadataDto>(StringComparer.Ordinal);
        foreach (var (key, value) in entries)
        {
            var original = system.GetValueOrDefault(key);
            var changed = !string.Equals(original, value, StringComparison.Ordinal);
            var protection = TranslationProtection.Decide(key, locked.Contains(key));
            if (changed || protection.Mode is not null)
            {
                result[key] = new BundleMetadataDto(
                    original,
                    changed ? value : null,
                    changed,
                    protection.Mode is not null,
                    protection.Mode,
                    protection.ReasonKey,
                    OverrideModules.Of(key),
                    original is null ? [] : PlaceholderValidator.Extract(original));
            }
        }

        return result;
    }
}
