// <copyright file="RefreshOaiCashierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RefreshOaiCashierCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="cashiers">The cashiers.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshOaiCashierCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiCashiers cashiers, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshOaiCashierCommand, OaiCashierDto>
{
    /// <inheritdoc/>
    public Task<OaiCashierDto> Handle(RefreshOaiCashierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiCashierDto> HandleCoreAsync(RefreshOaiCashierCommand request, CancellationToken cancellationToken)
    {
        var row = await cashiers.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.GetCashier(row.RemoteId), cancellationToken).ConfigureAwait(false);
        OaiCashiers.Apply(row, reply.Record);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiCashierDto>(row);
    }
}
