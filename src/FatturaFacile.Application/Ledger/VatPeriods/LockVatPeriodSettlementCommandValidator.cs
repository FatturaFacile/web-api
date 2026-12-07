// <copyright file="LockVatPeriodSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Validates <see cref="LockVatPeriodSettlementCommand"/> with the rules of <see cref="VatPeriodRequestValidator{T}"/>.
/// </summary>
public sealed class LockVatPeriodSettlementCommandValidator : VatPeriodRequestValidator<LockVatPeriodSettlementCommand>;
