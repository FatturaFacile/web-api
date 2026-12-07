// <copyright file="CalculatedWithholdingSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// A withholding settlement with its lines.
/// </summary>
/// <param name="Settlement">The settlement.</param>
/// <param name="Lines">The lines.</param>
public sealed record CalculatedWithholdingSettlement(WithholdingSettlement Settlement, IReadOnlyList<WithholdingSettlementLine> Lines);
