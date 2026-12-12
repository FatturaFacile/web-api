// <copyright file="CalculateRebateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Calculates the rebate of an active agreement up to a date and accrues what was gained since the last accrual (Laravel
/// "AgreementController::calculate").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record CalculateRebateCommand(Guid AgreementId) : ICommand<RebateCalculationDto>, ITransactionalRequest
{
    /// <summary>Gets the calculation date; today when not sent.</summary>
    public Optional<DateOnly?> AsOf { get; init; }
}
