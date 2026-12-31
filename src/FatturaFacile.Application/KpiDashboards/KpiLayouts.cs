// <copyright file="KpiLayouts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Finds, provisions and presents cockpit layouts.</summary>
/// <param name="dashboards">The cockpits.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="session">The request context.</param>
/// <param name="mapper">The mapper.</param>
public sealed class KpiLayouts(IRepository<KpiDashboard> dashboards, IRepository<KpiWidget> widgets, KpiSession session, IMapper mapper)
{
    /// <summary>The columns of the grid.</summary>
    public const int Columns = 12;

    private const int RowHeight = 80;
    private const int DefaultRefreshSeconds = 300;
    private const int DefaultWidth = 4;
    private const int DefaultHeight = 3;

    /// <summary>The route a widget drills down to.</summary>
    /// <param name="code">The indicator.</param>
    /// <returns>The template.</returns>
    public static string DrillDownTemplate(string code) => "/kpi-dashboards/drill-down/" + code + "?period={period}&segment={segment}";

    /// <summary>A cockpit the caller may read: a system default or their own.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cockpit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">Unknown or another member's cockpit.</exception>
    public async Task<KpiDashboard> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return dashboard is not null && IsReadable(dashboard)
            ? dashboard
            : throw KpiErrors.DashboardNotFound();
    }

    /// <summary>The caller's latest layout of a role, else the preconfigured cockpit, created on first use.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cockpit and its widgets.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No custom cockpit yet.</exception>
    public Task<(KpiDashboard Dashboard, IReadOnlyList<KpiWidget> Widgets)> OfRoleAsync(string role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        return OfRoleAsyncCoreAsync(role, cancellationToken);
    }

    /// <summary>The widgets of a cockpit in order.</summary>
    /// <param name="dashboardId">The cockpit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The widgets.</returns>
    public async Task<IReadOnlyList<KpiWidget>> WidgetsAsync(Guid dashboardId, CancellationToken cancellationToken)
    {
        var rows = await widgets.ListAsync(w => w.DashboardId == dashboardId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(w => w.SortOrder)];
    }

    /// <summary>Adds a new cockpit.</summary>
    /// <param name="role">The role.</param>
    /// <param name="userId">The owner.</param>
    /// <param name="titleKey">The title key.</param>
    /// <param name="refreshSeconds">The reload interval.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cockpit.</returns>
    public async Task<KpiDashboard> CreateAsync(string role, Guid? userId, string? titleKey, int refreshSeconds, CancellationToken cancellationToken)
    {
        var dashboard = new KpiDashboard
        {
            RoleCode = role,
            UserId = userId,
            TitleKey = titleKey,
            GridColumns = Columns,
            GridRowHeight = RowHeight,
            RefreshIntervalSeconds = refreshSeconds,
            Version = 1,
        };
        dashboard.AssignTenant(session.TenantId);
        await dashboards.AddAsync(dashboard, cancellationToken).ConfigureAwait(false);
        return dashboard;
    }

    /// <summary>A widget of an indicator with its default visualisation and comparison.</summary>
    /// <param name="dashboardId">The cockpit.</param>
    /// <param name="kpi">The indicator.</param>
    /// <param name="sortOrder">The order.</param>
    /// <returns>The widget.</returns>
    public KpiWidget NewWidget(Guid dashboardId, KpiDefinition kpi, int sortOrder)
    {
        ArgumentNullException.ThrowIfNull(kpi);
        var widget = new KpiWidget
        {
            DashboardId = dashboardId,
            KpiCode = kpi.Code,
            WidgetType = kpi.WidgetType,
            DefaultTimeComparison = string.Equals(kpi.Code, KpiCodes.RevenueYtdVsBudget, StringComparison.Ordinal) ? KpiVocabulary.Budget : KpiVocabulary.Yoy,
            SortOrder = sortOrder,
        };
        widget.AssignTenant(session.TenantId);
        return widget;
    }

    /// <summary>A cockpit with its widgets as a contract.</summary>
    /// <param name="dashboard">The cockpit.</param>
    /// <param name="rows">The widgets.</param>
    /// <returns>The contract.</returns>
    public KpiLayoutDto Present(KpiDashboard dashboard, IReadOnlyList<KpiWidget> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var head = mapper.Map<KpiDashboardDto>(dashboard);
        List<KpiSavedWidgetDto> saved = [.. rows.Select(Saved)];
        return new KpiLayoutDto(
            head.Id,
            head.RoleCode,
            head.TitleKey,
            head.CustomTitle,
            head.LayoutGrid,
            head.RefreshIntervalSeconds,
            head.IsSystemDefault,
            head.Version,
            saved);
    }

    private static KpiSavedWidgetDto Saved(KpiWidget widget) => new(
        widget.Id,
        widget.KpiCode,
        widget.WidgetType,
        "GetExecutiveKpiCockpitQuery:" + widget.KpiCode,
        widget.DefaultTimeComparison,
        widget.ThresholdRulesJson is null ? null : JsonSerializer.Deserialize<JsonElement>(widget.ThresholdRulesJson),
        DrillDownTemplate(widget.KpiCode),
        widget.SortOrder,
        new KpiPositionDto(widget.GridX, widget.GridY, widget.GridW, widget.GridH));

    private async Task<(KpiDashboard Dashboard, IReadOnlyList<KpiWidget> Widgets)> OfRoleAsyncCoreAsync(string role, CancellationToken cancellationToken)
    {
        var userId = session.UserId;
        var own = await dashboards.ListAsync(d => d.RoleCode == role && d.UserId == userId && !d.IsSystemDefault, cancellationToken).ConfigureAwait(false);
        if (own.OrderByDescending(d => d.UpdatedAt ?? d.CreatedAt).ThenByDescending(d => d.Id).FirstOrDefault() is { } custom)
        {
            return (custom, await WidgetsAsync(custom.Id, cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(role, KpiVocabulary.Custom, StringComparison.Ordinal))
        {
            throw KpiErrors.NoCustomCockpit();
        }

        var system = await dashboards.ListAsync(d => d.RoleCode == role && d.IsSystemDefault, cancellationToken).ConfigureAwait(false);
        if (system.OrderBy(d => d.Id).FirstOrDefault() is { } existing)
        {
            return (existing, await WidgetsAsync(existing.Id, cancellationToken).ConfigureAwait(false));
        }

        var dashboard = await CreateAsync(role, userId: null, "KPI_DASHBOARDS.DASHBOARD_" + role.ToUpperInvariant(), DefaultRefreshSeconds, cancellationToken).ConfigureAwait(false);
        dashboard.IsSystemDefault = true;
        List<KpiWidget> created = [];
        foreach (var (kpi, slot) in KpiCatalogue.OfRole(role).Select((k, i) => (k, i)))
        {
            var widget = NewWidget(dashboard.Id, kpi, slot);
            var column = slot % 3;
            var row = slot / 3;
            (widget.GridX, widget.GridY) = (column * DefaultWidth, row * DefaultHeight);
            (widget.GridW, widget.GridH) = (DefaultWidth, DefaultHeight);
            await widgets.AddAsync(widget, cancellationToken).ConfigureAwait(false);
            created.Add(widget);
        }

        return (dashboard, created);
    }

    private bool IsReadable(KpiDashboard dashboard) =>
        dashboard.TenantId == session.TenantId && (dashboard.UserId ?? session.UserId) == session.UserId;
}
