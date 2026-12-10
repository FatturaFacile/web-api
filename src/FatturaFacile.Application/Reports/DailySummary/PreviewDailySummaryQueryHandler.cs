// <copyright file="PreviewDailySummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using MediatR;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Handles <see cref="PreviewDailySummaryQuery"/>.
/// </summary>
/// <param name="access">The report access.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="directory">The account directory.</param>
/// <param name="aggregator">The summary builder.</param>
/// <param name="renderer">The summary renderer.</param>
public sealed class PreviewDailySummaryQueryHandler(
    ReportAccess access,
    ReportSettingsReader reader,
    IMfaDirectory directory,
    DailySummaryAggregator aggregator,
    DailySummaryRenderer renderer) : IRequestHandler<PreviewDailySummaryQuery, DailySummaryPreviewDto>
{
    /// <inheritdoc/>
    public Task<DailySummaryPreviewDto> Handle(PreviewDailySummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<string> RequestedModules(PreviewDailySummaryQuery query, Stored<NotificationPreference> preference)
    {
        var requested = new bool?[]
        {
            query.IncludeDashboard, query.IncludeBilling, query.IncludeDeadlines, query.IncludeCrm, query.IncludeCalendar,
            query.IncludeInventory, query.IncludeSupport, query.IncludeNews, query.IncludeInsights,
        };
        var stored = preference.Value.SelectedModules();
        return [.. ReportModules.All.Where((module, index) => requested[index] ?? (!preference.Saved || stored.Contains(module, StringComparer.Ordinal)))];
    }

    private async Task<DailySummaryPreviewDto> HandleCoreAsync(PreviewDailySummaryQuery query, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var tenant = await reader.FindTenantAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw ReportErrors.TenantRequired();
        var settings = await reader.SettingsAsync(tenantId, tenant, cancellationToken).ConfigureAwait(false);
        var preference = await reader.PreferenceAsync(tenantId, userId, settings.Value, tenant, cancellationToken).ConfigureAwait(false);
        var account = (await directory.ListAsync([userId], cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var locale = query.Language ?? preference.Value.Language;
        var summary = await aggregator.AggregateAsync(
            new DailySummaryRequest(tenant, settings.Value, userId, account?.Name ?? string.Empty, account?.Email ?? string.Empty, locale, RequestedModules(query, preference)),
            cancellationToken).ConfigureAwait(false);
        var rendering = await renderer.RenderAsync(summary, settings.Value, cancellationToken).ConfigureAwait(false);
        return new DailySummaryPreviewDto(rendering.Html, rendering.Text, summary);
    }
}
