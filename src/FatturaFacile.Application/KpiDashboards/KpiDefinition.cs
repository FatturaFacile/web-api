// <copyright file="KpiDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An indicator of the catalog.</summary>
/// <param name="Code">The code.</param>
/// <param name="Role">The role cockpit it belongs to.</param>
/// <param name="WidgetType">The default visualisation.</param>
/// <param name="IsMonetary">Whether it is an amount of money converted to the display currency.</param>
/// <param name="IsStock">Whether it is a position at a date (closing rate) rather than a flow (average rate).</param>
/// <param name="SourceDocumentType">The documents behind it.</param>
public sealed record KpiDefinition(string Code, string Role, string WidgetType, bool IsMonetary, bool IsStock, string SourceDocumentType)
{
    /// <summary>Gets the translation key of the title.</summary>
    public string TitleKey => "KPI_DASHBOARDS.KPI_" + Code.ToUpperInvariant();
}
