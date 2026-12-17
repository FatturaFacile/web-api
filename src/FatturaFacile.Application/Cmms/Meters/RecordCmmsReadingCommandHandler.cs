// <copyright file="RecordCmmsReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Domain.Cmms;
using MediatR;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Handles <see cref="RecordCmmsReadingCommand"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="recorder">The meter recorder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordCmmsReadingCommandHandler(CmmsAssetBook book, CmmsMeterRecorder recorder, IMapper mapper)
    : IRequestHandler<RecordCmmsReadingCommand, CmmsReadingDto>
{
    /// <inheritdoc/>
    public Task<CmmsReadingDto> Handle(RecordCmmsReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsReadingDto> HandleCoreAsync(RecordCmmsReadingCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var message = request.Reading with { Source = CmmsVocabulary.ManualSource, ExternalRef = null };
        var reading = await recorder.RecordAsync(asset.Id, message, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CmmsReadingDto>(reading);
    }
}
