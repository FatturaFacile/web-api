// <copyright file="SaveKpiLayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// Handles <see cref="SaveKpiLayoutCommand"/>: the caller's own layout is updated; anything else, a preconfigured cockpit
/// included, becomes a new copy of the caller.
/// </summary>
/// <param name="session">The request context.</param>
/// <param name="layouts">The layouts.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="dashboards">The cockpits.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveKpiLayoutCommandHandler(
    KpiSession session,
    KpiLayouts layouts,
    IRepository<KpiWidget> widgets,
    IRepository<KpiDashboard> dashboards,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveKpiLayoutCommand, KpiLayoutDto>
{
    /// <inheritdoc/>
    public Task<KpiLayoutDto> Handle(SaveKpiLayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Field(int index, string name) => string.Create(CultureInfo.InvariantCulture, $"widgets[{index}].{name}");

    private static void Check(IReadOnlyList<KpiWidgetInput> items, KpiAccess access)
    {
        HashSet<string> seen = [with(StringComparer.Ordinal)];
        foreach (var (item, index) in items.Select((w, i) => (w, i)))
        {
            var kpi = KpiCatalogue.Find(item.KpiCode)!;
            if (!seen.Add(kpi.Code))
            {
                throw KpiErrors.WidgetDuplicated(Field(index, "kpi_code"));
            }

            if (!access.CanOpen(kpi.Role))
            {
                throw KpiErrors.AccessDenied();
            }

            if (item.X + item.W > KpiLayouts.Columns)
            {
                throw KpiErrors.WidgetGridBounds(Field(index, "w"));
            }
        }
    }

    private async Task<KpiDashboard> UpdateAsync(KpiDashboard existing, SaveKpiLayoutCommand request, int refresh, CancellationToken cancellationToken)
    {
        if (request.ExpectedVersion.Value is { } expected && expected != existing.Version)
        {
            throw KpiErrors.LayoutChanged();
        }

        foreach (var widget in await layouts.WidgetsAsync(existing.Id, cancellationToken).ConfigureAwait(false))
        {
            widgets.Remove(widget);
        }

        existing.CustomTitle = request.CustomTitle.Value ?? existing.CustomTitle;
        existing.RefreshIntervalSeconds = refresh;
        existing.Version++;
        dashboards.Update(existing);
        return existing;
    }

    private async Task<KpiDashboard> CopyAsync(KpiDashboard? source, string role, string? title, int refresh, CancellationToken cancellationToken)
    {
        var copy = await layouts
            .CreateAsync(role, session.UserId, source?.TitleKey ?? "KPI_DASHBOARDS.DASHBOARD_CUSTOM", refresh, cancellationToken)
            .ConfigureAwait(false);
        copy.CustomTitle = title;
        return copy;
    }

    private async Task<KpiLayoutDto> HandleCoreAsync(SaveKpiLayoutCommand request, CancellationToken cancellationToken)
    {
        var access = await session.AccessAsync(cancellationToken).ConfigureAwait(false);
        Check(request.Widgets, access);

        var existing = request.DashboardId.Value is { } id ? await layouts.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var role = existing?.RoleCode ?? request.Role.Value ?? KpiVocabulary.Custom;
        if (!access.CanOpen(role))
        {
            throw KpiErrors.AccessDenied();
        }

        var refresh = request.RefreshIntervalSeconds.Value!.Value;
        var dashboard = existing is { IsSystemDefault: false } && existing.UserId == session.UserId
            ? await UpdateAsync(existing, request, refresh, cancellationToken).ConfigureAwait(false)
            : await CopyAsync(existing, role, request.CustomTitle.Value, refresh, cancellationToken).ConfigureAwait(false);

        List<KpiWidget> saved = [];
        foreach (var (item, index) in request.Widgets.Select((w, i) => (w, i)))
        {
            var widget = layouts.NewWidget(dashboard.Id, KpiCatalogue.Find(item.KpiCode)!, index);
            widget.WidgetType = item.WidgetType ?? widget.WidgetType;
            widget.DefaultTimeComparison = item.DefaultTimeComparison ?? widget.DefaultTimeComparison;
            (widget.GridX, widget.GridY, widget.GridW, widget.GridH) = (item.X!.Value, item.Y!.Value, item.W!.Value, item.H!.Value);
            widget.ThresholdRulesJson = item.ThresholdRulesJson;
            await widgets.AddAsync(widget, cancellationToken).ConfigureAwait(false);
            saved.Add(widget);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return layouts.Present(dashboard, saved);
    }
}
