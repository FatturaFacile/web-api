// <copyright file="GetDiscountListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="GetDiscountListQuery"/>.</summary>
/// <param name="reader">The reader.</param>
public sealed class GetDiscountListQueryHandler(DiscountListReader reader) : IRequestHandler<GetDiscountListQuery, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(GetDiscountListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.DetailAsync(request.Id, cancellationToken);
    }
}
