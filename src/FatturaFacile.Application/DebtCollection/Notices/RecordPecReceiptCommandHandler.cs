// <copyright file="RecordPecReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="RecordPecReceiptCommand"/>.</summary>
/// <param name="reader">The notice reader.</param>
/// <param name="recorder">The receipt recorder.</param>
public sealed class RecordPecReceiptCommandHandler(NoticeReader reader, PecReceiptRecorder recorder) : IRequestHandler<RecordPecReceiptCommand, NoticeDto>
{
    /// <inheritdoc/>
    public Task<NoticeDto> Handle(RecordPecReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeDto> HandleCoreAsync(RecordPecReceiptCommand request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var receipt = new PecReceiptInput(request.Kind.Value!, request.MessageId.Value, request.ReceivedAt.Value, request.Notes.Value);
        await recorder.RecordAsync(notice, receipt, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
