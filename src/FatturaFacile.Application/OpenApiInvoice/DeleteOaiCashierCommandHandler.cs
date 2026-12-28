// <copyright file="DeleteOaiCashierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="DeleteOaiCashierCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="cashiers">The cashiers.</param>
/// <param name="rows">The cashiers of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOaiCashierCommandHandler(OaiStore store, OaiGatewayClient gateway, IRepository<OaiCashier> cashiers, OaiCashiers rows, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOaiCashierCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOaiCashierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOaiCashierCommand request, CancellationToken cancellationToken)
    {
        var row = await rows.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        _ = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.DeleteCashier(row.RemoteId), cancellationToken).ConfigureAwait(false);
        cashiers.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
