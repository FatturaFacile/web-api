// <copyright file="MarkCommissionStatementPaidCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="MarkCommissionStatementPaidCommand"/> (Laravel "SalesCommissionService::markPaid"): only an approved
/// statement is paid, and its commissions are paid with it.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="commissions">The commission repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MarkCommissionStatementPaidCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesCommissionStatement> statements,
    IRepository<SalesCommission> commissions,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<MarkCommissionStatementPaidCommand, CommissionStatementDto>
{
    /// <inheritdoc/>
    public Task<CommissionStatementDto> Handle(MarkCommissionStatementPaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionStatementDto> HandleCoreAsync(MarkCommissionStatementPaidCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var statement = await statements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesCommissionStatement), command.Id);
        var now = clock.UtcNow;
        statement.MarkPaid(now);
        statements.Update(statement);
        var held = await commissions.ListAsync(c => c.CommissionStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        foreach (var commission in held)
        {
            commission.MarkPaid(now);
            commissions.Update(commission);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CommissionStatementDto>(statement);
    }
}
