// <copyright file="PostCommissionStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="PostCommissionStatementCommand"/> (Laravel "SalesCommissionService::retryPosting"): only a statement
/// waiting for the ledger can be posted; a refusal is stored on the statement and then thrown, so the caller reads the reason.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="poster">The ledger accrual of the statement.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PostCommissionStatementCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesCommissionStatement> statements,
    CommissionStatementPoster poster,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<PostCommissionStatementCommand, CommissionStatementDto>
{
    /// <inheritdoc/>
    public Task<CommissionStatementDto> Handle(PostCommissionStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionStatementDto> HandleCoreAsync(PostCommissionStatementCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var statement = await statements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesCommissionStatement), command.Id);
        statement.EnsurePendingPosting();
        var refusal = await poster.TryPostAsync(statement, cancellationToken).ConfigureAwait(false);
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return refusal is null
            ? mapper.Map<CommissionStatementDto>(statement)
            : throw new BusinessRuleViolationException(SalesCommissionStatement.PostingRefusedCode, refusal);
    }
}
