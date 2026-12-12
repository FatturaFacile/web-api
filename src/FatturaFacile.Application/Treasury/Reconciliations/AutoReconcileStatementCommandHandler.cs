// <copyright file="AutoReconcileStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Handles <see cref="AutoReconcileStatementCommand"/> (Laravel "BankReconciliationService::runAutoReconciliation"): a reconciliation is
/// opened for the statement, and each open line that names the reference of a payment of a batch is matched with it (money coming in with
/// a Ri.Ba. collection, money going out with a credit transfer) and the payment is cleared. When no line is left open the reconciliation is
/// completed.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="matcher">The matcher of the payments.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AutoReconcileStatementCommandHandler(
    ReconciliationRepositories repositories,
    PaymentLineMatcher matcher,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AutoReconcileStatementCommand, BankReconciliationDto>
{
    /// <summary>The confidence of a match by reference.</summary>
    public const decimal ReferenceConfidence = 100m;

    /// <inheritdoc/>
    public Task<BankReconciliationDto> Handle(AutoReconcileStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.BankStatementId.Value!.Value, cancellationToken);
    }

    private async Task<BankAccount> AccountOfAsync(BankStatement statement, CancellationToken cancellationToken)
    {
        var account = statement.BankAccountId is { } id
            ? await repositories.BankAccounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : (await repositories.BankAccounts.ListAsync(a => a.Iban == statement.AccountIban, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return account ?? throw ReconciliationErrors.StatementWithoutAccount();
    }

    private async Task<BankReconciliationDto> HandleCoreAsync(Guid statementId, CancellationToken cancellationToken)
    {
        var statement = await repositories.Statements.GetByIdAsync(statementId, cancellationToken).ConfigureAwait(false)
            ?? throw ReconciliationErrors.StatementNotFound();
        var account = await AccountOfAsync(statement, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var number = string.Create(CultureInfo.InvariantCulture, $"REC-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}");
        var reconciliation = new BankReconciliation(account.Id, number, statement.StatementDate, statement.StatementDate, statement.ClosingBalance ?? 0m, account.CurrentBalance);
        await repositories.Reconciliations.AddAsync(reconciliation, cancellationToken).ConfigureAwait(false);
        var lines = await repositories.Lines.ListAsync(l => l.BankStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        var taken = new HashSet<Guid>();
        var matched = 0;
        foreach (var line in lines.Where(l => !l.Reconciled).OrderBy(l => l.LineNumber))
        {
            if (await matcher.FindAsync(line, taken, cancellationToken).ConfigureAwait(false) is not { } payment)
            {
                continue;
            }

            var type = string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal) ? ReconciliationMatch.CustomerPayment : ReconciliationMatch.SupplierPayment;
            await repositories.Matches.AddAsync(new ReconciliationMatch(reconciliation.Id, line.Id, type, payment.Id, ReconciliationMatch.ExactReference, line.Amount, ReferenceConfidence, currentUser.UserId), cancellationToken).ConfigureAwait(false);
            line.MatchEntity(type, payment.Id, line.Amount);
            payment.Clear();
            repositories.Lines.Update(line);
            repositories.PaymentLines.Update(payment);
            _ = taken.Add(payment.Id);
            matched++;
        }

        var reconciled = lines.Count(l => l.Reconciled) + matched;
        statement.ApplyReconciliation(reconciled);
        repositories.Statements.Update(statement);
        if (reconciled == lines.Count)
        {
            reconciliation.Complete();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReconciliationPresenter.Present(reconciliation);
    }
}
