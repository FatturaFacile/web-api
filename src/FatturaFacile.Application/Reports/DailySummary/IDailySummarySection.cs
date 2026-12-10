// <copyright file="IDailySummarySection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The data of one section of the ERP daily summary. A feature module registers an implementation to fill its section; a
/// section nobody fills is reported as not available.
/// </summary>
public interface IDailySummarySection
{
    /// <summary>Gets the section key, see "ReportModules".</summary>
    public string Module { get; }

    /// <summary>Builds the section.</summary>
    /// <param name="context">The company, user and time the report is for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The section, as a JSON-serializable value.</returns>
    public Task<object?> BuildAsync(DailySummaryContext context, CancellationToken cancellationToken);
}
