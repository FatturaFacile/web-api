// <copyright file="CreateOaiCashierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="CreateOaiCashierCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="cashiers">The cashiers.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOaiCashierCommandHandler(OaiStore store, OaiGatewayClient gateway, IRepository<OaiCashier> cashiers, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOaiCashierCommand, OaiCashierDto>
{
    /// <inheritdoc/>
    public Task<OaiCashierDto> Handle(CreateOaiCashierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiCashierDto> HandleCoreAsync(CreateOaiCashierCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var payload = new JsonObject { ["email"] = request.Email, ["name"] = request.Name, ["fiscal_id"] = request.FiscalId };
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.CreateCashier(payload), cancellationToken).ConfigureAwait(false);
        var remoteId = OaiText.Cut(OaiText.Read(reply.Record, "id"), 100);
        if (string.IsNullOrEmpty(remoteId))
        {
            throw OaiErrors.IdentifierMissing();
        }

        var row = new OaiCashier { RemoteId = remoteId };
        OaiCashiers.Apply(row, payload);
        OaiCashiers.Apply(row, reply.Record);
        await cashiers.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiCashierDto>(row);
    }
}
