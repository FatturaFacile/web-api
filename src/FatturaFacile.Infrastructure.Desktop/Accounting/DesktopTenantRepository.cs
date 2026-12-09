// <copyright file="DesktopTenantRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// The platform tenants of the module ledger on the desktop. The desktop keeps its tenants in its own table (the legacy tenant
/// rows the sign-in and the tenant screens manage); the module ledger needs the platform view of the active tenant (currency,
/// fiscal identifiers, preferences such as the posting accounts), so this repository builds it from the legacy row, read only.
/// </summary>
/// <param name="context">The desktop database context.</param>
public sealed class DesktopTenantRepository(FatturaFacileDbContext context) : IRepository<Tenant>
{
    private const string FallbackName = "Tenant";

    private const string PreferencesKey = "preferences";

    /// <summary>
    /// Builds the platform tenant of a legacy tenant row.
    /// </summary>
    /// <param name="legacy">The legacy tenant.</param>
    /// <returns>The platform tenant, with the identifier of the legacy tenant.</returns>
    public static Tenant ToPlatform(FatturaFacile.Domain.Entities.Tenant legacy)
    {
        ArgumentNullException.ThrowIfNull(legacy);

        var name = string.IsNullOrWhiteSpace(legacy.Name) ? FallbackName : legacy.Name;
        var country = string.IsNullOrWhiteSpace(legacy.Country) ? "IT" : legacy.Country;
        var currency = string.IsNullOrWhiteSpace(legacy.DefaultCurrency) ? "EUR" : legacy.DefaultCurrency;
        var tenant = new Tenant(name, string.IsNullOrWhiteSpace(legacy.LegalName) ? name : legacy.LegalName, country, currency).WithIdentity(legacy.Id);
        tenant.SetFiscalIdentifiers(legacy.FiscalCode, legacy.VatNumber, legacy.UidNumber);
        ApplySettings(tenant, legacy.Settings);
        return tenant;
    }

    /// <inheritdoc/>
    public IQueryable<Tenant> Query() => LoadAll().AsQueryable();

    /// <inheritdoc/>
    public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var legacy = await context.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        return legacy is null ? null : ToPlatform(legacy);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Tenant>> ListAsync(Expression<Func<Tenant, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var all = await LoadAllAsync(cancellationToken).ConfigureAwait(false);
        return predicate is null ? all : [.. all.Where(predicate.Compile())];
    }

    /// <inheritdoc/>
    public Task<bool> AnyAsync(Expression<Func<Tenant, bool>> predicate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return AnyCoreAsync(predicate, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> CountAsync(Expression<Func<Tenant, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        (await ListAsync(predicate, cancellationToken).ConfigureAwait(false)).Count;

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The desktop tenants are managed through the legacy tenant rows.</exception>
    public Task AddAsync(Tenant entity, CancellationToken cancellationToken = default) => throw ReadOnly();

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The desktop tenants are managed through the legacy tenant rows.</exception>
    public void Update(Tenant entity) => throw ReadOnly();

    /// <inheritdoc/>
    /// <exception cref="NotSupportedException">The desktop tenants are managed through the legacy tenant rows.</exception>
    public void Remove(Tenant entity) => throw ReadOnly();

    private static NotSupportedException ReadOnly() =>
        new("The platform tenant of the desktop is read from the legacy tenant row; change the legacy tenant instead.");

    private static Dictionary<string, JsonElement> ToMap(JsonElement properties)
    {
        Dictionary<string, JsonElement> map = [with(StringComparer.Ordinal)];
        using var enumerator = properties.EnumerateObject();
        while (enumerator.MoveNext())
        {
            map[enumerator.Current.Name] = enumerator.Current.Value.Clone();
        }

        return map;
    }

    private static void ApplySettings(Tenant tenant, string? settings)
    {
        if (string.IsNullOrWhiteSpace(settings))
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(settings);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            tenant.MergeSettings(ToMap(document.RootElement));
            if (document.RootElement.TryGetProperty(PreferencesKey, out var preferences) && preferences.ValueKind == JsonValueKind.Object)
            {
                using var groups = preferences.EnumerateObject();
                while (groups.MoveNext())
                {
                    if (groups.Current.Value.ValueKind == JsonValueKind.Object)
                    {
                        ApplyPreferenceGroup(tenant, groups.Current);
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Settings that are not JSON are not preferences: the tenant keeps its defaults.
        }
    }

    private static void ApplyPreferenceGroup(Tenant tenant, JsonProperty group)
    {
        try
        {
            _ = tenant.UpdatePreferences(group.Name, ToMap(group.Value));
        }
        catch (ArgumentOutOfRangeException)
        {
            // A preference group the platform does not know is not a posting preference.
        }
    }

    private async Task<bool> AnyCoreAsync(Expression<Func<Tenant, bool>> predicate, CancellationToken cancellationToken) =>
        (await ListAsync(predicate, cancellationToken).ConfigureAwait(false)).Count > 0;

    private List<Tenant> LoadAll() => [.. context.Tenants.AsNoTracking().Where(t => t.DeletedAt == null).ToList().Select(ToPlatform)];

    private async Task<IReadOnlyList<Tenant>> LoadAllAsync(CancellationToken cancellationToken) =>
        [.. (await context.Tenants.AsNoTracking().Where(t => t.DeletedAt == null).ToListAsync(cancellationToken).ConfigureAwait(false)).Select(ToPlatform)];
}
