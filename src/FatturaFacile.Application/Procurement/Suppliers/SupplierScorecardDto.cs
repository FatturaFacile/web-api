// <copyright file="SupplierScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The quarterly scorecard of a supplier (Laravel "SupplierScorecardResource").
/// </summary>
/// <param name="Id">The scorecard.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="OtifPercentage">The on-time-in-full percentage.</param>
/// <param name="DefectPpm">The defects per million parts.</param>
/// <param name="CostSavingsAmount">The cost savings.</param>
/// <param name="ComplianceScore">The compliance score.</param>
/// <param name="RiskLevel">The risk level (low, medium or high).</param>
/// <param name="IsAvlActive">Whether the supplier was on the approved vendor list.</param>
/// <param name="ScorecardData">The detail figures of the quarter.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierScorecardDto(
    Guid Id,
    Guid SupplierId,
    int Year,
    int Quarter,
    decimal OtifPercentage,
    int DefectPpm,
    decimal CostSavingsAmount,
    decimal ComplianceScore,
    string RiskLevel,
    bool IsAvlActive,
    JsonElement ScorecardData)
{
    /// <summary>
    /// Maps a scorecard to the response contract.
    /// </summary>
    /// <param name="scorecard">The scorecard.</param>
    /// <returns>The response record.</returns>
    public static SupplierScorecardDto From(SupplierScorecard scorecard)
    {
        ArgumentNullException.ThrowIfNull(scorecard);
        using var document = JsonDocument.Parse(scorecard.ScorecardData);
        return new SupplierScorecardDto(
            scorecard.Id,
            scorecard.SupplierId,
            scorecard.Year,
            scorecard.Quarter,
            scorecard.OtifPercentage,
            scorecard.DefectPpm,
            scorecard.CostSavingsAmount,
            scorecard.ComplianceScore,
            scorecard.RiskLevel,
            scorecard.IsAvlActive,
            document.RootElement.Clone());
    }
}
