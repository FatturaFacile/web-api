// <copyright file="ScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The profit and loss of a center with its descendants; amounts are decimal strings.</summary>
/// <param name="ExternalRevenue">The revenue of the controlling ledger.</param>
/// <param name="InternalTransfersIn">The credit for the transfers supplied.</param>
/// <param name="DirectCosts">The direct material and labor.</param>
/// <param name="IndirectCosts">The overheads and operating expenses.</param>
/// <param name="InternalTransfersOut">The charge for the transfers received.</param>
/// <param name="ContributionMargin">Revenue plus transfers supplied, less direct costs and transfers received.</param>
/// <param name="Ebit">The contribution margin less the indirect costs.</param>
/// <param name="CapitalEmployed">The invested capital.</param>
/// <param name="RocePct">EBIT over capital employed; null without capital or for cost and revenue centers.</param>
/// <param name="RoiPct">The operating profit over invested capital; the operating profit is the EBIT.</param>
public sealed record ScorecardDto(
    string ExternalRevenue,
    string InternalTransfersIn,
    string DirectCosts,
    string IndirectCosts,
    string InternalTransfersOut,
    string ContributionMargin,
    string Ebit,
    string CapitalEmployed,
    decimal? RocePct,
    decimal? RoiPct);
