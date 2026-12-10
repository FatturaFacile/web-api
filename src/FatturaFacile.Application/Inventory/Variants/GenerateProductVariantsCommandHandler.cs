// <copyright file="GenerateProductVariantsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="GenerateProductVariantsCommand"/>; an unknown parent (or a variant) is a 404.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="products">The product repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateProductVariantsCommandHandler(ProductVariantFactory factory, IRepository<CatalogProduct> products, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateProductVariantsCommand, GeneratedVariantsDto>
{
    /// <inheritdoc/>
    public Task<GeneratedVariantsDto> Handle(GenerateProductVariantsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeneratedVariantsDto> HandleCoreAsync(GenerateProductVariantsCommand command, CancellationToken cancellationToken)
    {
        var parent = await factory.GetParentAsync(command.ParentId, cancellationToken).ConfigureAwait(false);
        var matrix = command.Attributes.Value!
            .Select(pair => new KeyValuePair<string, IReadOnlyList<string>>(
                pair.Key.Trim(),
                VariantAttributes.MatrixValues(pair.Value)))
            .ToList();
        var combinations = ProductVariantFactory.Combinations(matrix);

        var existing = await factory.VariantsOfAsync(parent.Id, cancellationToken).ConfigureAwait(false);
        var known = existing.Select(v => ProductVariantFactory.Signature(v.OptionAttributes)).ToHashSet(StringComparer.Ordinal);
        var options = new VariantBuildOptions
        {
            PriceModifier = command.PriceModifier.Value,
            AutoGenerateSku = command.AutoGenerateSku.Value ?? true,
            GenerateBarcode = command.GenerateBarcode.Value ?? false,
            BarcodeType = BarcodeTypes.TryParse(command.BarcodeType.Value, out var barcodeType) ? barcodeType : BarcodeType.Ean13,
            DiscontinueOnZeroStock = command.DiscontinueOnZeroStock.Value ?? false,
            MinStock = command.MinStock.Value,
        };

        var takenSkus = new HashSet<string>(StringComparer.Ordinal);
        var takenBarcodes = new HashSet<string>(StringComparer.Ordinal);
        var created = new List<CatalogProduct>();
        var skipped = 0;
        var sequence = existing.Count;
        foreach (var combination in combinations)
        {
            if (!known.Add(ProductVariantFactory.Signature(combination)))
            {
                skipped++;
                continue;
            }

            sequence++;
            var variant = await factory.BuildAsync(parent, combination, options with { Sequence = sequence }, overrides: null, takenSkus, takenBarcodes, cancellationToken).ConfigureAwait(false);
            await products.AddAsync(variant, cancellationToken).ConfigureAwait(false);
            created.Add(variant);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GeneratedVariantsDto([.. created.Select(v => ProductVariantDto.From(v, stock: 0m))], created.Count, skipped);
    }
}
