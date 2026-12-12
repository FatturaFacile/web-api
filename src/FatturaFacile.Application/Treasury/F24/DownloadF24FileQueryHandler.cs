// <copyright file="DownloadF24FileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="DownloadF24FileQuery"/>.</summary>
/// <param name="store">The delegation reader.</param>
public sealed class DownloadF24FileQueryHandler(F24DelegationStore store) : IRequestHandler<DownloadF24FileQuery, F24FileDto>
{
    /// <inheritdoc/>
    public Task<F24FileDto> Handle(DownloadF24FileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24FileDto> HandleCoreAsync(DownloadF24FileQuery request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var entratel = string.Equals(delegation.ExportFormat, F24ExportFormats.Entratel, StringComparison.Ordinal);
        var content = (entratel ? delegation.EntratelContent : delegation.FileContent) ?? throw F24Errors.NotGenerated();
        var name = (entratel ? delegation.EntratelFileName : delegation.FileName)!;
        return new F24FileDto(Encoding.UTF8.GetBytes(content), name, entratel ? delegation.EntratelHash : delegation.FileHash);
    }
}
