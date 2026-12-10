// <copyright file="UpdateProductVariantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Validates <see cref="UpdateProductVariantCommand"/>: the fields sent follow the rules of the creation, a SKU may be kept, and
/// the attributes must not repeat another variant of the same parent.
/// </summary>
public sealed class UpdateProductVariantCommandValidator : AbstractValidator<UpdateProductVariantCommand>
{
    private readonly IRepository<CatalogProduct> _products;
    private readonly ITenantProvider _tenants;
    private readonly ProductVariantFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProductVariantCommandValidator"/> class.
    /// </summary>
    /// <param name="products">The product repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    /// <param name="factory">The variant factory.</param>
    public UpdateProductVariantCommandValidator(IRepository<CatalogProduct> products, ITenantProvider tenants, ProductVariantFactory factory)
    {
        _products = products;
        _tenants = tenants;
        _factory = factory;

        _ = When(c => c.Sku.HasValue, () =>
            RuleFor(c => c.Sku.Value)
                .NotEmpty()
                .WithMessage("The sku field must be a string.")
                .MaximumLength(CatalogProduct.SkuMaxLength)
                .MustAsync(IsSkuAvailableAsync)
                .WithMessage("The sku has already been taken.")
                .OverridePropertyName("sku"));

        _ = When(c => c.Barcode.Value is not null, () =>
            RuleFor(c => c.Barcode.Value)
                .MaximumLength(CatalogProduct.BarcodeMaxLength)
                .OverridePropertyName("barcode"));

        _ = When(c => c.Price.HasValue, () =>
            RuleFor(c => c.Price.Value)
                .NotNull()
                .WithMessage("The price field must be a number.")
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The price field must be at least 0.")
                .OverridePropertyName("price"));

        _ = When(c => c.MinStock.Value is not null, () =>
            RuleFor(c => c.MinStock.Value)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The min stock field must be at least 0.")
                .OverridePropertyName("min_stock"));

        _ = When(c => c.IsActive.HasValue, () =>
            RuleFor(c => c.IsActive.Value)
                .NotNull()
                .WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));

        _ = When(c => c.DiscontinueOnZeroStock.HasValue, () =>
            RuleFor(c => c.DiscontinueOnZeroStock.Value)
                .NotNull()
                .WithMessage("The discontinue on zero stock field must be true or false.")
                .OverridePropertyName(VariantAttributes.DiscontinueFlag));

        _ = When(c => c.Attributes.HasValue, () => RuleFor(c => c).CustomAsync(ValidateAttributesAsync));
    }

    private async Task<bool> IsSkuAvailableAsync(UpdateProductVariantCommand command, string? sku, CancellationToken cancellationToken)
    {
        var tenant = _tenants.TenantId;
        var ignore = command.VariantId;
        return string.IsNullOrEmpty(sku) || !await _products.AnyAsync(p => p.TenantId == tenant && p.Sku == sku && p.Id != ignore, cancellationToken).ConfigureAwait(false);
    }

    private async Task ValidateAttributesAsync(UpdateProductVariantCommand command, ValidationContext<UpdateProductVariantCommand> context, CancellationToken cancellationToken)
    {
        if (command.Attributes.Value is not { Count: > 0 } attributes)
        {
            context.AddFailure("attributes", "The attributes field must be an array with at least 1 item.");
            return;
        }

        if (!VariantAttributes.Validate(attributes, context))
        {
            return;
        }

        var variant = await _products.GetByIdAsync(command.VariantId, cancellationToken).ConfigureAwait(false);
        if (variant is { IsVariant: true, ParentId: { } parentId }
            && await _factory.CombinationExistsAsync(parentId, VariantAttributes.Options(attributes), variant.Id, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure("attributes", VariantMessages.DuplicateCombination);
        }
    }
}
