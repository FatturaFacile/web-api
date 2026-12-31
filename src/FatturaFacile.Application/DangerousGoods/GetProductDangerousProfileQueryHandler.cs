// <copyright file="GetProductDangerousProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Reads a profile.</summary>
/// <param name="products">The products dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
public sealed class GetProductDangerousProfileQueryHandler(
    DangerousProducts products,
    IRepository<ProductDangerousProfile> profiles)
    : IRequestHandler<GetProductDangerousProfileQuery, ProductDangerousProfileDto?>
{
    /// <inheritdoc/>
    public Task<ProductDangerousProfileDto?> Handle(GetProductDangerousProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductDangerousProfileDto?> HandleCoreAsync(GetProductDangerousProfileQuery request, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(request.ProductId, cancellationToken).ConfigureAwait(false);
        var id = product.Id;
        var profile = (await profiles.ListAsync(p => p.ProductId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return profile is null ? null : await products.ViewAsync(profile, cancellationToken).ConfigureAwait(false);
    }
}
