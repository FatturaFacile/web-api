// <copyright file="VatPeriodSettlementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// The refusals of the VAT period settlements ("vat/settlements"), with the codes the translations use.
/// </summary>
public static class VatPeriodSettlementErrors
{
    /// <summary>
    /// The code of a period settlement that does not exist.
    /// </summary>
    public const string PeriodNotFound = "ledger_vat_period_settlement_not_found";

    /// <summary>
    /// Creates the refusal of a period settlement that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(PeriodNotFound, "The VAT period settlement does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a period that is locked already.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException AlreadyLocked() =>
        RequestValidationException.ForField("period", "The VAT period is locked already.");
}
