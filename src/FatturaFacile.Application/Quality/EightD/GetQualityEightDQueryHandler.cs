// <copyright file="GetQualityEightDQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="GetQualityEightDQuery"/>.</summary>
/// <param name="book">The 8D book.</param>
public sealed class GetQualityEightDQueryHandler(QualityEightDBook book) : IRequestHandler<GetQualityEightDQuery, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(GetQualityEightDQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(GetQualityEightDQuery request, CancellationToken cancellationToken) =>
        await book.DescribeAsync(await book.Reports.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
