// <copyright file="PayStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="PayStatementCommand"/> (Laravel "StatementService::markPaid"): an approved or invoiced statement is settled,
/// but not while the collection of one of its invoices is no longer reconciled.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="lifecycle">The rules of the transitions.</param>
/// <param name="statements">The statements.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayStatementCommandHandler(
    StatementReader reader,
    StatementLifecycle lifecycle,
    IRepository<Statement> statements,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PayStatementCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(PayStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementDto> HandleCoreAsync(PayStatementCommand command, CancellationToken cancellationToken)
    {
        var statement = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        StatementLifecycle.AssertStatus(statement, [StatementStatuses.Approved, StatementStatuses.Invoiced], StatementErrors.OnlyApprovedCanBePaid);
        await lifecycle.AssertPayoutNotBlockedAsync(statement, cancellationToken).ConfigureAwait(false);
        var paidAt = command.PaidOn.Value is { } day ? day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : clock.UtcNow;
        statement.MarkPaid(paidAt, command.Reference.Value);
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
