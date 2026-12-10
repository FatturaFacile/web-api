// <copyright file="CreateProductVariantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Validates <see cref="CreateProductVariantCommand"/>: a unique SKU of at most 50 characters, one to five valid attributes that
/// do not repeat an existing variant of the parent, a price and a minimum stock that are not negative, a barcode of at most 50
/// characters.
/// </summary>
public sealed class CreateProductVariantCommandValidator : AbstractValidator<CreateProductVariantCommand>
{
    private readonly IRepository<CatalogProduct> _products;
    private readonly ITenantProvider _tenants;
    private readonly ProductVariantFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProductVariantCommandValidator"/> class.
    /// </summary>
    /// <param name="products">The product repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    /// <param name="factory">The variant factory.</param>
    public CreateProductVariantCommandValidator(IRepository<CatalogProduct> products, ITenantProvider tenants, ProductVariantFactory factory)
    {
        _products = products;
        _tenants = tenants;
        _factory = factory;

        _ = When(c => c.Sku.Value is not null, () =>
            RuleFor(c => c.Sku.Value)
                .MaximumLength(CatalogProduct.SkuMaxLength)
                .MustAsync(IsSkuAvailableAsync)
                .WithMessage("The sku has already been taken.")
                .OverridePropertyName("sku"));

        _ = When(c => c.Barcode.Value is not null, () =>
            RuleFor(c => c.Barcode.Value)
                .MaximumLength(CatalogProduct.BarcodeMaxLength)
                .OverridePropertyName("barcode"));

        _ = When(c => c.Price.Value is not null, () =>
            RuleFor(c => c.Price.Value)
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

        _ = RuleFor(c => c).CustomAsync(ValidateAttributesAsync);
    }

    private async Task<bool> IsSkuAvailableAsync(CreateProductVariantCommand command, string? sku, CancellationToken cancellationToken)
    {
        var tenant = _tenants.TenantId;
        return string.IsNullOrEmpty(sku) || !await _products.AnyAsync(p => p.TenantId == tenant && p.Sku == sku, cancellationToken).ConfigureAwait(false);
    }

    private async Task ValidateAttributesAsync(CreateProductVariantCommand command, ValidationContext<CreateProductVariantCommand> context, CancellationToken cancellationToken)
    {
        if (command.Attributes.Value is not { Count: > 0 } attributes)
        {
            context.AddFailure("attributes", "The attributes field is required.");
            return;
        }

        if (!VariantAttributes.Validate(attributes, context))
        {
            return;
        }

        if (await _factory.CombinationExistsAsync(command.ParentId, VariantAttributes.Options(attributes), exceptVariantId: null, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure("attributes", VariantMessages.DuplicateCombination);
        }
    }
}
