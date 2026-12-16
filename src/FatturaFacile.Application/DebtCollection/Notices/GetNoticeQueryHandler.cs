// <copyright file="GetNoticeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="GetNoticeQuery"/>.</summary>
/// <param name="reader">The notice reader.</param>
public sealed class GetNoticeQueryHandler(NoticeReader reader) : IRequestHandler<GetNoticeQuery, NoticeDto>
{
    /// <inheritdoc/>
    public Task<NoticeDto> Handle(GetNoticeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeDto> HandleCoreAsync(GetNoticeQuery request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
