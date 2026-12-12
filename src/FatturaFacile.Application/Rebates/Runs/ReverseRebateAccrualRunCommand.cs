// <copyright file="ReverseRebateAccrualRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Reverses the latest accrual run of an agreement (Laravel "SupplierProgramController::reverseRun"): its accruals are cancelled, the
/// contributions it accrued are planned again and its ledger entry is reversed.
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record ReverseRebateAccrualRunCommand(Guid RunId) : ICommand<RebateAccrualRunDto>, ITransactionalRequest
{
    /// <summary>Gets why the run is reversed.</summary>
    public Optional<string?> Reason { get; init; }
}
