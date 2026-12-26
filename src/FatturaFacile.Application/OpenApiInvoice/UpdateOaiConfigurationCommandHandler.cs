// <copyright file="UpdateOaiConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="UpdateOaiConfigurationCommand"/>. Without a known member nothing is sent.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOaiConfigurationCommandHandler(OaiStore store, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOaiConfigurationCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(UpdateOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(UpdateOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var payload = OaiPayloadFields.ForUpdate(row.Country, request.Body);
        if (payload.Count == 0)
        {
            return mapper.Map<OaiConfigurationDto>(row);
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.UpdateConfiguration(row.Country, row.FiscalId, payload), cancellationToken).ConfigureAwait(false);
        OaiConfigurationMirror.Apply(row, reply.Record, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
