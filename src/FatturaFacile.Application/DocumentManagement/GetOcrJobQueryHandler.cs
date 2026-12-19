// <copyright file="GetOcrJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetOcrJobQuery"/>.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The OCR job finder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOcrJobQueryHandler(DmsAccess access, DmsOcrJobFinder finder, IMapper mapper)
    : IRequestHandler<GetOcrJobQuery, DmsOcrJobDto>
{
    /// <inheritdoc/>
    public Task<DmsOcrJobDto> Handle(GetOcrJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsOcrJobDto> HandleCoreAsync(GetOcrJobQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var (job, _) = await finder.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var dto = mapper.Map<DmsOcrJobDto>(job);
        return request.IncludeText ? dto : dto with { TextContent = null };
    }
}
