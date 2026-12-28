// <copyright file="RefreshOaiConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RefreshOaiConfigurationCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshOaiConfigurationCommandHandler(OaiStore store, OaiGatewayClient gateway, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshOaiConfigurationCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(RefreshOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(RefreshOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.GetConfiguration(row.Country, row.FiscalId), cancellationToken).ConfigureAwait(false);
        OaiConfigurationMirror.Apply(row, reply.Record, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
