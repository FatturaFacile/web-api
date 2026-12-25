// <copyright file="GetMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetMatrixQuery"/>.</summary>
/// <param name="worksheets">The stored results.</param>
/// <param name="matrix">The presentation.</param>
public sealed class GetMatrixQueryHandler(GroupWorksheetService worksheets, GroupMatrixBuilder matrix) : IRequestHandler<GetMatrixQuery, MatrixDto>
{
    /// <inheritdoc/>
    public Task<MatrixDto> Handle(GetMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MatrixDto> HandleCoreAsync(GetMatrixQuery request, CancellationToken cancellationToken)
    {
        var worksheet = await worksheets.LoadAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        return await matrix.BuildAsync(worksheet, cancellationToken).ConfigureAwait(false);
    }
}
