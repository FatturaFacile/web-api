// <copyright file="UpdateOaiStoreCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="UpdateOaiStoreCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOaiStoreCommandHandler(OaiStore store, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOaiStoreCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(UpdateOaiStoreCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JsonNode Register(JsonObject source)
    {
        var register = new JsonObject { ["label"] = source["label"]!.DeepClone() };
        if (source["cr_id"] is { } id)
        {
            register["cr_id"] = id.DeepClone();
        }

        return register;
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(UpdateOaiStoreCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Country, OaiCountries.Italy, StringComparison.Ordinal))
        {
            throw OaiErrors.ItalianOnly();
        }

        var registers = ((JsonArray)request.Body["cash_registers"]!).OfType<JsonObject>().Select(Register);
#pragma warning disable IDE0028 // JsonArray is not a collection expression target.
        var payload = new JsonObject { ["cash_registers"] = new JsonArray([.. registers]) };
#pragma warning restore IDE0028
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var call = OaiGatewayRequest.UpdateStore(row.FiscalId, request.StoreId, payload);
        var reply = await gateway.SendAsync(gateway.Open(setting), call, cancellationToken).ConfigureAwait(false);
        OaiConfigurationMirror.Apply(row, reply.Record, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
