// <copyright file="ApproveCommissionStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="ApproveCommissionStatementCommand"/> (Laravel "SalesCommissionService::approve"): the statement and its
/// commissions are approved and saved first; then the accrual in the ledger is tried, and a refusal is stored on the statement
/// (ledger status pending, the reason in the ledger error) while the approval stands.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="commissions">The commission repository.</param>
/// <param name="poster">The ledger accrual of the statement.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ApproveCommissionStatementCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesCommissionStatement> statements,
    IRepository<SalesCommission> commissions,
    CommissionStatementPoster poster,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ApproveCommissionStatementCommand, CommissionStatementDto>
{
    /// <inheritdoc/>
    public Task<CommissionStatementDto> Handle(ApproveCommissionStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionStatementDto> HandleCoreAsync(ApproveCommissionStatementCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var statement = await statements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesCommissionStatement), command.Id);
        statement.Approve(currentUser.UserId, clock.UtcNow);
        statements.Update(statement);
        var held = await commissions.ListAsync(c => c.CommissionStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        foreach (var commission in held)
        {
            commission.Approve();
            commissions.Update(commission);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await poster.TryPostAsync(statement, cancellationToken).ConfigureAwait(false);
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CommissionStatementDto>(statement);
    }
}
