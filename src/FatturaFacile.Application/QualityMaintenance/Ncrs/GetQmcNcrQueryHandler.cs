// <copyright file="GetQmcNcrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="GetQmcNcrQuery"/>.</summary>
/// <param name="book">The book.</param>
public sealed class GetQmcNcrQueryHandler(NcrBook book) : IRequestHandler<GetQmcNcrQuery, QmcNcrDto>
{
    /// <inheritdoc/>
    public Task<QmcNcrDto> Handle(GetQmcNcrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return book.DescribeAsync(request.Id, cancellationToken);
    }
}
