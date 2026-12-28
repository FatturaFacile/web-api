// <copyright file="TenantCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// <see cref="ITenantCalendar"/> that reads the time zone from the "company" preferences of the tenant.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class TenantCalendar(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IDateTimeProvider clock) : ITenantCalendar
{
    private const string CompanyGroup = "company";
    private const string TimezoneKey = "timezone";

    /// <summary>Gets the time zone name in the "company" preferences of a tenant.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The name; null when not set.</returns>
    public static string? ZoneName(Tenant? tenant) =>
        tenant is not null && tenant.Preferences().TryGetValue(CompanyGroup, out var company)
            ? StringProperty(company, TimezoneKey)
            : null;

    /// <inheritdoc/>
    public async Task<DateOnly> TodayAsync(CancellationToken cancellationToken) =>
        DateOnly.FromDateTime(await NowAsync(cancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public async Task<DateTime> NowAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var zone = tenantProvider.TenantId is { } id
            ? await FindZoneAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        return zone is null ? now : TimeZoneInfo.ConvertTimeFromUtc(now, zone);
    }

    private static string? StringProperty(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private async Task<TimeZoneInfo?> FindZoneAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var name = ZoneName(tenant);
        return name is not null && TimeZoneInfo.TryFindSystemTimeZoneById(name, out var zone) ? zone : null;
    }
}
