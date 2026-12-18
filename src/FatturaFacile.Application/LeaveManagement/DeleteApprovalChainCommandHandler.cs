// <copyright file="DeleteApprovalChainCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="DeleteApprovalChainCommand"/>.</summary>
/// <param name="chains">The chains.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteApprovalChainCommandHandler(IRepository<LmApprovalChain> chains, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteApprovalChainCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteApprovalChainCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteApprovalChainCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var chain = await chains.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.ChainNotFound();
        chains.Remove(chain);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
