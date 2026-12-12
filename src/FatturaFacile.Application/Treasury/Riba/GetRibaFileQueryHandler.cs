// <copyright file="GetRibaFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="GetRibaFileQuery"/> (Laravel "RibaController::file").
/// </summary>
/// <param name="presentations">The presentations.</param>
public sealed class GetRibaFileQueryHandler(IRepository<RibaPresentation> presentations) : IRequestHandler<GetRibaFileQuery, RibaFileDto>
{
    /// <inheritdoc/>
    public Task<RibaFileDto> Handle(GetRibaFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.BatchId, cancellationToken);
    }

    private async Task<RibaFileDto> HandleCoreAsync(Guid batchId, CancellationToken cancellationToken)
    {
        var presentation = (await presentations.ListAsync(p => p.PaymentBatchId == batchId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RibaErrors.BatchNotFound();
        return presentation.FlatFile is { } file && presentation.FileName is { } name
            ? new RibaFileDto(name, file)
            : throw RibaErrors.FileNotExported();
    }
}
