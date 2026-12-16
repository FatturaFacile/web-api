// <copyright file="SendNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dispatch;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="SendNoticeCommand"/>.</summary>
/// <param name="reader">The notice reader.</param>
/// <param name="dispatcher">The notice dispatcher.</param>
public sealed class SendNoticeCommandHandler(NoticeReader reader, NoticeDispatcher dispatcher) : IRequestHandler<SendNoticeCommand, NoticeDto>
{
    /// <inheritdoc/>
    public Task<NoticeDto> Handle(SendNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeDto> HandleCoreAsync(SendNoticeCommand request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await dispatcher.SendAsync(notice, request.Channel.Value, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
