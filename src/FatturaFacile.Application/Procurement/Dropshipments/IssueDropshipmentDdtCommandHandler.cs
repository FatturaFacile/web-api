// <copyright file="IssueDropshipmentDdtCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Issues the custom transport document of a dropshipment once; a second request returns the same document (Laravel policy "dispatch").
/// </summary>
/// <param name="access">The access to the dropshipments.</param>
/// <param name="issuer">The issuer of the transport document.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueDropshipmentDdtCommandHandler(
    DropshipmentAccess access,
    DropshipDdtIssuer issuer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IssueDropshipmentDdtCommand, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(IssueDropshipmentDdtCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(IssueDropshipmentDdtCommand request, CancellationToken cancellationToken)
    {
        var dropship = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var order = await access.OrderOfAsync(dropship, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireDispatchable(order);
        if (dropship.DdtNumber is null)
        {
            await issuer.IssueAsync(dropship, order, request.Transport, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return DropshipmentPresenter.Map(dropship);
    }
}
