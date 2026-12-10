// <copyright file="DailySummaryAggregator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Reports;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Builds the ERP daily summary (Laravel "ErpDailySummaryAggregator"): the header with the company, the recipient and the time,
/// and one section per module the recipient and the company have on. The data of a section comes from the registered
/// <see cref="IDailySummarySection"/> of that module; a module without one is reported as not available.
/// </summary>
/// <param name="sections">The registered sections.</param>
/// <param name="clock">The clock.</param>
public sealed class DailySummaryAggregator(IEnumerable<IDailySummarySection> sections, IDateTimeProvider clock)
{
    /// <summary>Builds the summary.</summary>
    /// <param name="request">What to build.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<DailySummaryDto> AggregateAsync(DailySummaryRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AggregateCoreAsync(request, cancellationToken);
    }

    private static TimeZoneInfo ResolveTimeZone(string id) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone) ? zone : TimeZoneInfo.Utc;

    private async Task<DailySummaryDto> AggregateCoreAsync(DailySummaryRequest request, CancellationToken cancellationToken)
    {
        var tenant = request.Tenant;
        var zone = ResolveTimeZone(request.Settings.Timezone);
        var localNow = TimeZoneInfo.ConvertTime(new DateTimeOffset(clock.UtcNow, TimeSpan.Zero), zone);
        var enabled = request.Settings.EffectiveEnabledModules();
        var selected = ReportModules.All.Where(m => request.RequestedModules.Contains(m, StringComparer.Ordinal) && enabled.Contains(m, StringComparer.Ordinal)).ToList();
        var context = new DailySummaryContext(tenant.Id, request.UserId, request.Locale, localNow, tenant.DefaultCurrency);
        var data = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var module in selected)
        {
            var section = sections.FirstOrDefault(s => string.Equals(s.Module, module, StringComparison.Ordinal));
            data[module] = section is null
                ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["available"] = false }
                : await section.BuildAsync(context, cancellationToken).ConfigureAwait(false);
        }

        return new DailySummaryDto(
            localNow,
            localNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            request.Settings.Timezone,
            tenant.DefaultCurrency,
            request.Locale,
            new DailySummaryTenantDto(tenant.Id, tenant.Name, tenant.LegalName, tenant.Country),
            new DailySummaryUserDto(request.UserId, request.UserName, request.UserEmail),
            selected,
            data);
    }
}
