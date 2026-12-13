// <copyright file="DownloadSedaMessageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Handles <see cref="DownloadSedaMessageQuery"/>.</summary>
/// <param name="messages">The messages.</param>
public sealed class DownloadSedaMessageQueryHandler(IRepository<SedaMessage> messages) : IRequestHandler<DownloadSedaMessageQuery, SedaFileDto>
{
    /// <inheritdoc/>
    public Task<SedaFileDto> Handle(DownloadSedaMessageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SedaFileDto> HandleCoreAsync(DownloadSedaMessageQuery request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return message?.Payload is { } payload
            ? new SedaFileDto(message.Reference + ".xml", payload)
            : throw SedaErrors.MessageNotFound();
    }
}
