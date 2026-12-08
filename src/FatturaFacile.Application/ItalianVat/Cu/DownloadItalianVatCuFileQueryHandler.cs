// <copyright file="DownloadItalianVatCuFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="DownloadItalianVatCuFileQuery"/>.
/// </summary>
/// <param name="reader">The reader.</param>
/// <param name="senders">The sender reader.</param>
/// <param name="clock">The clock.</param>
public sealed class DownloadItalianVatCuFileQueryHandler(ItalianVatCuReader reader, ItalianVatCuSenderReader senders, IDateTimeProvider clock)
    : IRequestHandler<DownloadItalianVatCuFileQuery, ItalianVatExportFile>
{
    /// <inheritdoc />
    public Task<ItalianVatExportFile> Handle(DownloadItalianVatCuFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatExportFile> HandleCoreAsync(DownloadItalianVatCuFileQuery query, CancellationToken cancellationToken)
    {
        var sender = await senders.ReadAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.ListAsync(query.Year, cancellationToken).ConfigureAwait(false);
        return ItalianVatCuTelematicFile.Build(sender, query.Year, rows, clock.UtcNow);
    }
}
