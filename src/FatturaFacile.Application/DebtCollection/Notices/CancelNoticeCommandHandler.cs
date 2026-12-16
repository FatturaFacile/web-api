// <copyright file="CancelNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="CancelNoticeCommand"/>.</summary>
/// <param name="reader">The notice reader.</param>
/// <param name="writer">The notice writer.</param>
public sealed class CancelNoticeCommandHandler(NoticeReader reader, NoticeWriter writer) : IRequestHandler<CancelNoticeCommand, NoticeDto>
{
    /// <inheritdoc/>
    public Task<NoticeDto> Handle(CancelNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeDto> HandleCoreAsync(CancelNoticeCommand request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await writer.CancelAsync(notice, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
