// <copyright file="IngestTelemetryReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Handles <see cref="IngestTelemetryReadingCommand"/>.</summary>
/// <param name="ingester">The ingester.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IngestTelemetryReadingCommandHandler(CmmsTelemetryIngester ingester, IMapper mapper)
    : IRequestHandler<IngestTelemetryReadingCommand, CmmsReadingDto>
{
    /// <inheritdoc/>
    public Task<CmmsReadingDto> Handle(IngestTelemetryReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsReadingDto> HandleCoreAsync(IngestTelemetryReadingCommand request, CancellationToken cancellationToken)
    {
        var reading = await ingester.IngestAsync(request.Reading, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CmmsReadingDto>(reading);
    }
}
