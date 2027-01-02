// <copyright file="AutoMatchBankLinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="AutoMatchBankLinesCommand"/> with the same rules as the reconciliation of one statement.
/// </summary>
/// <param name="lines">The statement lines.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class AutoMatchBankLinesCommandHandler(
    IRepository<BankStatementLine> lines,
    BankLineReconciler reconciler,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy) : IRequestHandler<AutoMatchBankLinesCommand, BankAutoMatchDto>
{
    /// <inheritdoc/>
    public Task<BankAutoMatchDto> Handle(AutoMatchBankLinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<BankAutoMatchDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var open = await executor
            .ToListAsync(lines.Query().Where(l => !l.Reconciled).Select(l => l.BankStatementId), cancellationToken)
            .ConfigureAwait(false);
        var matched = 0;
        foreach (var statementId in open.Distinct())
        {
            matched += await reconciler.ReconcileStatementAsync(statementId, cancellationToken).ConfigureAwait(false);

            // Saved per statement, so the next one sees the invoices this one has settled.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await academy.PublishAsync(
                AcademyErpEvents.BankReconciliationCompleted,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["bank_statement_id"] = statementId },
                cancellationToken).ConfigureAwait(false);
        }

        return new BankAutoMatchDto(open.Count, matched);
    }
}
