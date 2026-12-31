// <copyright file="RunOaiStoreActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RunOaiStoreActionCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="events">The journal.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunOaiStoreActionCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiStoreEvents events, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RunOaiStoreActionCommand, OaiStoreEventDto>
{
    /// <inheritdoc/>
    public Task<OaiStoreEventDto> Handle(RunOaiStoreActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiStoreEventDto> HandleCoreAsync(RunOaiStoreActionCommand request, CancellationToken cancellationToken)
    {
        var payload = OaiPayloadFields.ForStoreAction(request.Action, request.Body);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var call = OaiGatewayRequest.StoreAction(request.StoreId, request.Action, payload);
        var reply = await gateway.SendAsync(gateway.Open(setting), call, cancellationToken).ConfigureAwait(false);
        var row = await events.FindOrAddAsync(OaiText.Cut(OaiText.Read(reply.Body, "event_id"), 100), cancellationToken).ConfigureAwait(false);
        row.FiscalId = OaiText.Read(request.Body, "fiscal_id");
        row.StoreId = request.StoreId;
        row.Action = request.Action;
        row.RequestDataJson = payload.ToJsonString();
        row.ResponseJson = reply.Body?.ToJsonString();
        row.OccurredAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiStoreEventDto>(row);
    }
}
