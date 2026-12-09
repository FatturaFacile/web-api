// <copyright file="ReturnProcurementGoodsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Returns received goods to the supplier (Laravel "PurchaseReturnController::store", which has no policy check).
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="processor">The processor of the purchase returns.</param>
/// <param name="ledger">The entry of the returned goods.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReturnProcurementGoodsCommandHandler(
    PurchaseOrderAccess access,
    PurchaseReturnProcessor processor,
    IPurchaseReturnJournalPoster ledger,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReturnProcurementGoodsCommand, PurchaseReturnDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReturnDto> Handle(ReturnProcurementGoodsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReturnDto> HandleCoreAsync(ReturnProcurementGoodsCommand request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new UnauthenticatedException();
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var (purchaseReturn, lines) = await processor.ProcessAsync(order, request.Input, user, cancellationToken).ConfigureAwait(false);
        purchaseReturn.LinkJournalEntry(await ledger.PostAsync(purchaseReturn, lines, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReturn(purchaseReturn, lines);
    }
}
