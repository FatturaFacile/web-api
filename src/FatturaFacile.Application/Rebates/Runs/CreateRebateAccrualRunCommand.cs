// <copyright file="CreateRebateAccrualRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Runs the accrual of a supplier agreement for one period (Laravel "SupplierProgramController::createRun"): it accrues what the rebate
/// gained since the previous runs, attributes the qualifying invoices to the run and books the accrual when the agreement has its two
/// accounts. A period already covered by a posted run returns that run.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record CreateRebateAccrualRunCommand(Guid AgreementId) : ICommand<RebateAccrualRunDto>, ITransactionalRequest
{
    /// <summary>Gets the last day of the period; today when not sent.</summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>Gets the first day of a custom period.</summary>
    public Optional<DateOnly?> PeriodStart { get; init; }
}
