// <copyright file="GetNoticePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="GetNoticePdfQuery"/>.</summary>
/// <param name="reader">The notice reader.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetNoticePdfQueryHandler(NoticeReader reader, NoticePdfRenderer renderer) : IRequestHandler<GetNoticePdfQuery, NoticeFileDto>
{
    /// <inheritdoc/>
    public Task<NoticeFileDto> Handle(GetNoticePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeFileDto> HandleCoreAsync(GetNoticePdfQuery request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(notice, cancellationToken).ConfigureAwait(false);
        return new NoticeFileDto(pdf, notice.Number + ".pdf", "application/pdf");
    }
}
