// <copyright file="IngestTelemetryBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Handles <see cref="IngestTelemetryBatchCommand"/>.</summary>
/// <param name="ingester">The ingester.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IngestTelemetryBatchCommandHandler(CmmsTelemetryIngester ingester, IMapper mapper)
    : IRequestHandler<IngestTelemetryBatchCommand, TelemetryBatchDto>
{
    /// <inheritdoc/>
    public Task<TelemetryBatchDto> Handle(IngestTelemetryBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TelemetryBatchDto> HandleCoreAsync(IngestTelemetryBatchCommand request, CancellationToken cancellationToken)
    {
        var results = new List<TelemetryItemDto>();
        foreach (var message in request.Readings!)
        {
            try
            {
                var reading = await ingester.IngestAsync(message, cancellationToken).ConfigureAwait(false);
                results.Add(new TelemetryItemDto { Index = results.Count, Status = "accepted", Reading = mapper.Map<CmmsReadingDto>(reading) });
            }
            catch (DomainException refusal)
            {
                results.Add(new TelemetryItemDto { Index = results.Count, Status = "rejected", Error = refusal.Message, Code = refusal.Code });
            }
        }

        var accepted = results.Count(x => x.Reading is not null);
        return new TelemetryBatchDto { Accepted = accepted, Rejected = results.Count - accepted, Results = results };
    }
}
