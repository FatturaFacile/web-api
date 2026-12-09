// <copyright file="VoidStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="VoidStatementCommand"/> (Laravel "StatementService::void"): a statement that was not invoiced or paid is
/// cancelled, its lines give back what they settled on the ledger entries and the Enasarco and FIRR balance of the year returns to
/// the figures it had before the statement.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="statements">The statements.</param>
/// <param name="entries">The ledger entries.</param>
/// <param name="balances">The yearly balances.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VoidStatementCommandHandler(
    StatementReader reader,
    IRepository<Statement> statements,
    IRepository<CommissionEntry> entries,
    IRepository<AgentYearBalance> balances,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VoidStatementCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(VoidStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<StatementDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var statement = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        StatementLifecycle.AssertStatus(statement, [StatementStatuses.Draft, StatementStatuses.Approved], StatementErrors.CannotVoid);
        foreach (var line in await reader.LinesOfAsync(statement.Id, cancellationToken).ConfigureAwait(false))
        {
            var entry = await entries.GetByIdAsync(line.EntryId, cancellationToken).ConfigureAwait(false);
            if (entry is null)
            {
                continue;
            }

            entry.RemoveStatementPayment(line.CommissionAmount);
            entries.Update(entry);
        }

        var year = statement.PeriodEnd.Year;
        var balance = (await balances.ListAsync(b => b.AgentProfileId == statement.AgentProfileId && b.Year == year, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (balance is not null && YearBalanceSnapshot.TryRestore(statement.FiscalSnapshot, balance))
        {
            balances.Update(balance);
        }

        statement.Void();
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
