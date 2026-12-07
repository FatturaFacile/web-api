// <copyright file="ConsolidationAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An adjustment of a consolidation run with its lines, as the API returns it (Laravel "ConsolidationRunResource", adjustments).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="AdjustmentType">The type of the adjustment.</param>
/// <param name="RelationId">The intercompany relation, if any.</param>
/// <param name="MemberTenantId">The member, if any.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount with four decimals.</param>
/// <param name="Lines">The lines in order.</param>
public sealed record ConsolidationAdjustmentDto(
    Guid Id,
    string AdjustmentType,
    Guid? RelationId,
    Guid? MemberTenantId,
    string Description,
    string Amount,
    IReadOnlyList<ConsolidationAdjustmentLineDto> Lines)
{
    /// <summary>
    /// Builds the DTO of an adjustment.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <param name="lines">The lines of the adjustment.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationAdjustmentDto From(ConsolidationAdjustment adjustment, IEnumerable<ConsolidationAdjustmentLine> lines)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        ArgumentNullException.ThrowIfNull(lines);
        return new ConsolidationAdjustmentDto(
            adjustment.Id,
            adjustment.AdjustmentType,
            adjustment.RelationId,
            adjustment.MemberTenantId,
            adjustment.Description,
            ConsolidationNumbers.Text(adjustment.Amount),
            [.. lines.OrderBy(l => l.LineNumber).Select(ConsolidationAdjustmentLineDto.From)]);
    }
}
