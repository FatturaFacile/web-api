// <copyright file="UpdateOaiCashRegisterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="UpdateOaiCashRegisterCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOaiCashRegisterCommandHandler(OaiStore store, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOaiCashRegisterCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(UpdateOaiCashRegisterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(UpdateOaiCashRegisterCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Country, OaiCountries.Italy, StringComparison.Ordinal))
        {
            throw OaiErrors.ItalianOnly();
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var call = OaiGatewayRequest.UpdateCashRegister(row.FiscalId, request.StoreId, request.CashRegisterId, new JsonObject { ["label"] = request.Label });
        var reply = await gateway.SendAsync(gateway.Open(setting), call, cancellationToken).ConfigureAwait(false);
        OaiConfigurationMirror.Apply(row, reply.Record, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
