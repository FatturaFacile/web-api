// <copyright file="ApproveStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="ApproveStatementCommand"/> (Laravel "StatementService::approve"): only a draft statement is approved, and
/// not while the collection of one of its invoices is no longer reconciled.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="lifecycle">The rules of the transitions.</param>
/// <param name="statements">The statements.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveStatementCommandHandler(
    StatementReader reader,
    StatementLifecycle lifecycle,
    IRepository<Statement> statements,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveStatementCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(ApproveStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<StatementDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var statement = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        StatementLifecycle.AssertStatus(statement, [StatementStatuses.Draft], StatementErrors.OnlyDraftCanBeApproved);
        await lifecycle.AssertPayoutNotBlockedAsync(statement, cancellationToken).ConfigureAwait(false);
        statement.Approve(currentUser.UserId, clock.UtcNow);
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
