// <copyright file="RecipientSettlementBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The facts behind a posted compensation.</summary>
/// <param name="Thresholds">The progress against limits after the payment.</param>
/// <param name="Notes">The informational codes.</param>
/// <param name="EffectiveWithholdingRate">The effective rate.</param>
public sealed record RecipientSettlementBreakdownDto(IReadOnlyList<CompensationThreshold> Thresholds, IReadOnlyList<string> Notes, decimal EffectiveWithholdingRate);
