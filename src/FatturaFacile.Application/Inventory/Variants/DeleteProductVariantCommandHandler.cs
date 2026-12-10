// <copyright file="DeleteProductVariantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="DeleteProductVariantCommand"/>: an unknown product (or one that is not a variant) is a 404, a variant that
/// is still referenced is a 422 on the "variant" field.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="references">The product reference checker.</param>
/// <param name="products">The product repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteProductVariantCommandHandler(ProductVariantFactory factory, IProductReferenceChecker references, IRepository<CatalogProduct> products, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProductVariantCommand, bool>
{
    /// <summary>
    /// The code of the rule violation raised when the variant is referenced.
    /// </summary>
    public const string ReferencedCode = "variant_has_references";

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteProductVariantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteProductVariantCommand command, CancellationToken cancellationToken)
    {
        var variant = await factory.GetVariantAsync(command.VariantId, cancellationToken).ConfigureAwait(false);
        if (await references.ExistsAsync(variant.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException(ReferencedCode, "variant", VariantMessages.VariantHasReferences);
        }

        products.Remove(variant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
