// <copyright file="DashboardPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Builds the dashboards a caller gets: owner name, rights and widgets.</summary>
/// <param name="widgets">The widgets.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DashboardPresenter(IRepository<BiDashboardWidget> widgets, BiAccess access, IMapper mapper)
{
    /// <summary>Maps dashboards the caller can open.</summary>
    /// <param name="dashboards">The dashboards.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the same order.</returns>
    public Task<IReadOnlyList<DashboardDto>> PresentAsync(IReadOnlyList<BiDashboard> dashboards, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dashboards);
        return PresentAllAsync(dashboards, cancellationToken);
    }

    /// <summary>Maps one dashboard with its widgets replaced by the given ones (changes not saved yet).</summary>
    /// <param name="dashboard">The dashboard.</param>
    /// <param name="current">The widgets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<DashboardDto> PresentAsync(BiDashboard dashboard, IEnumerable<BiDashboardWidget>? current, CancellationToken cancellationToken)
    {
        var result = (await PresentAsync([dashboard], cancellationToken).ConfigureAwait(false))[0];
        return current is null ? result : result with { Widgets = Order(current) };
    }

    private async Task<IReadOnlyList<DashboardDto>> PresentAllAsync(IReadOnlyList<BiDashboard> dashboards, CancellationToken cancellationToken)
    {
        var ids = dashboards.Select(d => d.Id).ToArray();
        var found = await widgets.ListAsync(w => ids.Contains(w.DashboardId), cancellationToken).ConfigureAwait(false);
        var byDashboard = found.ToLookup(w => w.DashboardId);
        var permissions = await access.PermissionsAsync(BiVocabulary.DashboardResource, ids, cancellationToken).ConfigureAwait(false);
        var names = await access.NamesAsync(dashboards.Select(d => d.OwnerId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. dashboards.Select(d =>
            {
                var level = access.Level(d, permissions);
                return mapper.Map<DashboardDto>(d) with
                {
                    OwnerName = names.GetValueOrDefault(d.OwnerId),
                    IsOwner = d.OwnerId == access.UserId,
                    CanEdit = string.Equals(level, BiVocabulary.Owner, StringComparison.Ordinal) || string.Equals(level, BiVocabulary.Edit, StringComparison.Ordinal),
                    Widgets = Order(byDashboard[d.Id]),
                };
            }),
        ];
    }

    private IReadOnlyList<WidgetDto> Order(IEnumerable<BiDashboardWidget> rows) =>
        [.. rows.OrderBy(w => w.LayoutY).ThenBy(w => w.LayoutX).ThenBy(w => w.Id).Select(mapper.Map<WidgetDto>)];
}
