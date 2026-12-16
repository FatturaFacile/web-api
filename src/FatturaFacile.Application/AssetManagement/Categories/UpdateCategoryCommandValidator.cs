// <copyright file="UpdateCategoryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Validates <see cref="UpdateCategoryCommand"/>.</summary>
public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCategoryCommandValidator"/> class.</summary>
    /// <param name="categories">The categories.</param>
    public UpdateCategoryCommandValidator(IRepository<AssetCategory> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);
        this.Check((command, failures) => CategoryRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => CategoryRules.CheckLookupsAsync(failures, command, command.Id, categories, cancellationToken));
    }
}
