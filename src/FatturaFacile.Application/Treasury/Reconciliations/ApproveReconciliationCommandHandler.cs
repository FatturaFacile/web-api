// <copyright file="ApproveReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Handles <see cref="ApproveReconciliationCommand"/> (Laravel "BankReconciliationService::approveReconciliation").
/// </summary>
/// <param name="reconciliations">The reconciliations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveReconciliationCommandHandler(IRepository<BankReconciliation> reconciliations, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveReconciliationCommand, BankReconciliationDto>
{
    /// <inheritdoc/>
    public Task<BankReconciliationDto> Handle(ApproveReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ReconciliationId, cancellationToken);
    }

    private async Task<BankReconciliationDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new ForbiddenAccessException();
        var reconciliation = await reconciliations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw ReconciliationErrors.ReconciliationNotFound();
        reconciliation.Approve(user, clock.UtcNow);
        reconciliations.Update(reconciliation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReconciliationPresenter.Present(reconciliation);
    }
}
