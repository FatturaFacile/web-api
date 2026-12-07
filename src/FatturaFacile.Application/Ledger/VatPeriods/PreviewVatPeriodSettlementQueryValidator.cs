// <copyright file="PreviewVatPeriodSettlementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Validates <see cref="PreviewVatPeriodSettlementQuery"/> with the rules of <see cref="VatPeriodRequestValidator{T}"/>.
/// </summary>
public sealed class PreviewVatPeriodSettlementQueryValidator : VatPeriodRequestValidator<PreviewVatPeriodSettlementQuery>;
