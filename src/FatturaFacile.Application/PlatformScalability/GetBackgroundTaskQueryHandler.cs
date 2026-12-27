// <copyright file="GetBackgroundTaskQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads a task of the user.</summary>
/// <param name="finder">The finder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetBackgroundTaskQueryHandler(BackgroundTaskFinder finder, IMapper mapper)
    : IRequestHandler<GetBackgroundTaskQuery, BackgroundTaskDto>
{
    /// <inheritdoc/>
    public Task<BackgroundTaskDto> Handle(GetBackgroundTaskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BackgroundTaskDto> HandleCoreAsync(GetBackgroundTaskQuery request, CancellationToken cancellationToken)
    {
        var task = await finder.OwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BackgroundTaskDto>(task);
    }
}
