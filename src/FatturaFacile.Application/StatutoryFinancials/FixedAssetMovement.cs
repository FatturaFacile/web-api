// <copyright file="FixedAssetMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The movements of a category of fixed assets in a year.</summary>
public sealed class FixedAssetMovement
{
    /// <summary>Gets or sets the cost at the start of the year.</summary>
    public decimal OpeningCost { get; set; }

    /// <summary>Gets or sets the additions.</summary>
    public decimal Additions { get; set; }

    /// <summary>Gets or sets the cost of the disposals.</summary>
    public decimal DisposalsCost { get; set; }

    /// <summary>Gets or sets the revaluations.</summary>
    public decimal Revaluations { get; set; }

    /// <summary>Gets or sets the impairments.</summary>
    public decimal Impairments { get; set; }

    /// <summary>Gets or sets the depreciation of the year.</summary>
    public decimal Depreciation { get; set; }

    /// <summary>Gets or sets the accumulated depreciation of the disposals.</summary>
    public decimal DisposalsAccumulated { get; set; }

    /// <summary>Gets or sets the accumulated depreciation at the end of the year.</summary>
    public decimal ClosingAccumulated { get; set; }

    /// <summary>Gets the columns of the table.</summary>
    /// <returns>The amounts by column.</returns>
    public IReadOnlyList<KeyValuePair<string, decimal>> Columns()
    {
        var closingCost = OpeningCost + Additions - DisposalsCost;
        return
        [
            new("opening_cost", OpeningCost),
            new("additions", Additions),
            new("disposals_cost", DisposalsCost),
            new("revaluations", Revaluations),
            new("impairments", Impairments),
            new("closing_cost", closingCost),
            new("opening_accumulated", ClosingAccumulated - Depreciation + DisposalsAccumulated),
            new("depreciation", Depreciation),
            new("disposals_accumulated", DisposalsAccumulated),
            new("closing_accumulated", ClosingAccumulated),
            new("net_book_value", closingCost + Revaluations - ClosingAccumulated - Impairments),
        ];
    }
}
