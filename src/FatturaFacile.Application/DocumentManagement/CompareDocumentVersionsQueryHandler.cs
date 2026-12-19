// <copyright file="CompareDocumentVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CompareDocumentVersionsQuery"/>.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CompareDocumentVersionsQueryHandler(DmsAccess access, DmsDocumentFinder finder, DmsVersionFinder versionFinder, IMapper mapper)
    : IRequestHandler<CompareDocumentVersionsQuery, DmsVersionComparisonDto>
{
    /// <inheritdoc/>
    public Task<DmsVersionComparisonDto> Handle(CompareDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsVersionComparisonDto> HandleCoreAsync(CompareDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var from = await versionFinder.RequireNumberAsync(document.Id, request.From!.Value, cancellationToken).ConfigureAwait(false);
        var to = await versionFinder.RequireNumberAsync(document.Id, request.To!.Value, cancellationToken).ConfigureAwait(false);
        return new DmsVersionComparisonDto(
            mapper.Map<DmsDocumentVersionDto>(from),
            mapper.Map<DmsDocumentVersionDto>(to),
            string.Equals(from.Sha256, to.Sha256, StringComparison.Ordinal),
            string.Equals(from.OriginalName, to.OriginalName, StringComparison.Ordinal),
            string.Equals(from.MimeType, to.MimeType, StringComparison.Ordinal),
            to.SizeBytes - from.SizeBytes);
    }
}
