// <copyright file="DashboardFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Calculates every widget of a dashboard; one that cannot be drawn carries its own error.</summary>
/// <param name="widgets">The widgets.</param>
/// <param name="reader">The data reader.</param>
/// <param name="failures">The failure texts.</param>
public sealed class DashboardFigures(IRepository<BiDashboardWidget> widgets, WidgetDataReader reader, BiFailureText failures)
{
    /// <summary>The figures of the widgets, in reading order.</summary>
    /// <param name="dashboard">The dashboard.</param>
    /// <param name="view">The choices of the viewer.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>Each widget with its figures.</returns>
    public Task<IReadOnlyList<(BiDashboardWidget Widget, WidgetDataDto Data)>> ReadAsync(BiDashboard dashboard, BiViewRequest view, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dashboard);
        ArgumentNullException.ThrowIfNull(view);
        return ReadCoreAsync(dashboard, view, cancellationToken);
    }

    private async Task<IReadOnlyList<(BiDashboardWidget Widget, WidgetDataDto Data)>> ReadCoreAsync(BiDashboard dashboard, BiViewRequest view, CancellationToken cancellationToken)
    {
        var id = dashboard.Id;
        var rows = await widgets.ListAsync(w => w.DashboardId == id, cancellationToken).ConfigureAwait(false);
        var result = new List<(BiDashboardWidget Widget, WidgetDataDto Data)>(rows.Count);
        foreach (var widget in rows.OrderBy(w => w.LayoutY).ThenBy(w => w.LayoutX).ThenBy(w => w.Id))
        {
            try
            {
                result.Add((widget, await reader.ReadAsync(dashboard, widget, view, cancellationToken).ConfigureAwait(false)));
            }
            catch (DomainException failure)
            {
                var text = await failures.ForAsync(failure, cancellationToken).ConfigureAwait(false);
                result.Add((widget, new WidgetDataDto(widget.Id, BiVocabulary.Error, text, Result: null, Pivot: null, Drill: null)));
            }
        }

        return result;
    }
}
