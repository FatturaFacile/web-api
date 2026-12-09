// <copyright file="GetTrialBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Queries;

/// <summary>
/// Builds the trial balance from the posted entries of the module journal for the ledger book, up to the end of the period.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="accounts">The ledger account repository.</param>
public sealed class GetTrialBalanceQueryHandler(DesktopJournal journal, IRepository<LedgerAccount> accounts) : IRequestHandler<GetTrialBalanceQuery, TrialBalanceResult>
{
    /// <inheritdoc/>
    public Task<TrialBalanceResult> Handle(GetTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var facts = journal.Facts(request.Ledger, request.To, request.CostCenterId);

        return Task.FromResult(TrialBalanceCalculator.Calculate(LedgerAccounts.Load(accounts), facts, request.From, request.To, request.Columns));
    }
}
