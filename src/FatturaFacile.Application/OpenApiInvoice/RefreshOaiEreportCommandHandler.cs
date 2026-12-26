// <copyright file="RefreshOaiEreportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RefreshOaiEreportCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="reports">The reports.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshOaiEreportCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiEreports reports, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshOaiEreportCommand, OaiEreportDto>
{
    /// <inheritdoc/>
    public Task<OaiEreportDto> Handle(RefreshOaiEreportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiEreportDto> HandleCoreAsync(RefreshOaiEreportCommand request, CancellationToken cancellationToken)
    {
        var row = await reports.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrEmpty(row.RemoteId))
        {
            return mapper.Map<OaiEreportDto>(row);
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.GetEreport(row.RemoteId), cancellationToken).ConfigureAwait(false);
        var answer = reply.Record;
        answer["id"] ??= row.RemoteId;
        OaiEreports.Apply(row, answer, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiEreportDto>(row);
    }
}
