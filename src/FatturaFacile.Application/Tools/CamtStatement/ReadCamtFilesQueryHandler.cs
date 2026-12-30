// <copyright file="ReadCamtFilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Handles <see cref="ReadCamtFilesQuery"/>.</summary>
public sealed class ReadCamtFilesQueryHandler : IRequestHandler<ReadCamtFilesQuery, CamtViewDto>
{
    /// <inheritdoc/>
    public Task<CamtViewDto> Handle(ReadCamtFilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(CamtViewReader.Read(request.Files));
    }
}
