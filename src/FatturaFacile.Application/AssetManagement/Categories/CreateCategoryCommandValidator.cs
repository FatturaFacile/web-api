// <copyright file="CreateCategoryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Validates <see cref="CreateCategoryCommand"/>.</summary>
public sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCategoryCommandValidator"/> class.</summary>
    /// <param name="categories">The categories.</param>
    public CreateCategoryCommandValidator(IRepository<AssetCategory> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);
        this.Check((command, failures) => CategoryRules.Check(failures, command, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => CategoryRules.CheckLookupsAsync(failures, command, Guid.Empty, categories, cancellationToken));
    }
}
