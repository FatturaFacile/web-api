// <copyright file="PreviewDepreciationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// Projects the depreciation of an asset book from the next period on, without writing anything (Laravel "DepreciationPreviewRequest"). The
/// numbers are sent as text so that a wrong value is reported with the validation errors.
/// </summary>
public sealed record PreviewDepreciationQuery : IQuery<IReadOnlyList<DepreciationPreviewRowDto>>
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the ledger type: statutory, tax, ifrs, management, civil or fiscal; statutory when left out.</summary>
    public Optional<string?> LedgerType { get; init; }

    /// <summary>Gets the period type: monthly, quarterly or yearly; yearly when left out.</summary>
    public Optional<string?> PeriodType { get; init; }

    /// <summary>Gets the most periods projected (1 to 600); 60 when left out.</summary>
    public Optional<string?> Periods { get; init; }

    /// <summary>Gets the units produced in each period (two decimals); 0 when left out.</summary>
    public Optional<string?> UnitsPerPeriod { get; init; }
}
