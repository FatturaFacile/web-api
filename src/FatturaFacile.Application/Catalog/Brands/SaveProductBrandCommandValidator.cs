// <copyright file="SaveProductBrandCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.Brands;

/// <summary>
/// Validates <see cref="SaveProductBrandCommand"/>: the name is required on creation, at most 100 characters and
/// unique among the brands of the tenant.
/// </summary>
public sealed class SaveProductBrandCommandValidator : AbstractValidator<SaveProductBrandCommand>
{
    private readonly IRepository<ProductBrand> _brands;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveProductBrandCommandValidator"/> class.
    /// </summary>
    /// <param name="brands">The brand repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SaveProductBrandCommandValidator(IRepository<ProductBrand> brands, ITenantProvider tenants)
    {
        _brands = brands;
        _tenants = tenants;

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .NotEmpty()
                .MaximumLength(ProductBrand.NameMaxLength)
                .MustAsync(IsNameAvailableAsync)
                .WithMessage("The name has already been taken.")
                .OverridePropertyName("name"));
    }

    private async Task<bool> IsNameAvailableAsync(SaveProductBrandCommand command, string? name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _brands.AnyAsync(b => b.TenantId == tenant && b.Name == name && b.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
