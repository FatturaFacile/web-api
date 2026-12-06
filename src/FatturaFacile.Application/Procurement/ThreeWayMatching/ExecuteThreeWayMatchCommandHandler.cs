// <copyright file="ExecuteThreeWayMatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Handles <see cref="ExecuteThreeWayMatchCommand"/>.
/// </summary>
/// <param name="recorder">The match recorder.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteThreeWayMatchCommandHandler(ThreeWayMatchRecorder recorder, IRepository<PurchaseOrder> orders, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteThreeWayMatchCommand, ThreeWayMatchLogDto>
{
    /// <inheritdoc/>
    public Task<ThreeWayMatchLogDto> Handle(ExecuteThreeWayMatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ThreeWayMatchLogDto> HandleCoreAsync(ExecuteThreeWayMatchCommand request, CancellationToken cancellationToken)
    {
        var log = await recorder.ExecuteAsync(request, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(log.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        return ThreeWayMatchPresenter.Map(log, order?.PoNumber);
    }
}
