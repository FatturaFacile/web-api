// <copyright file="SaveProductCategoryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.Categories;

/// <summary>
/// Validates <see cref="SaveProductCategoryCommand"/>: the name is required on creation, at most 100 characters and
/// unique among the categories of the tenant; the parent must be another existing category.
/// </summary>
public sealed class SaveProductCategoryCommandValidator : AbstractValidator<SaveProductCategoryCommand>
{
    private readonly IRepository<ProductCategory> _categories;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveProductCategoryCommandValidator"/> class.
    /// </summary>
    /// <param name="categories">The category repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SaveProductCategoryCommandValidator(IRepository<ProductCategory> categories, ITenantProvider tenants)
    {
        _categories = categories;
        _tenants = tenants;

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .NotEmpty()
                .MaximumLength(ProductCategory.NameMaxLength)
                .MustAsync(IsNameAvailableAsync)
                .WithMessage("The name has already been taken.")
                .OverridePropertyName("name"));

        _ = When(c => c.ParentId.Value is not null, () =>
            RuleFor(c => c.ParentId.Value)
                .Must((command, parent) => parent != command.Id)
                .WithMessage("The selected parent id is invalid.")
                .MustAsync(async (parent, cancellationToken) =>
                    await _categories.AnyAsync(category => category.Id == parent, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected parent id is invalid.")
                .OverridePropertyName("parent_id"));
    }

    private async Task<bool> IsNameAvailableAsync(SaveProductCategoryCommand command, string? name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _categories.AnyAsync(c => c.TenantId == tenant && c.Name == name && c.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
