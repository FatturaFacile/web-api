// <copyright file="UpdateCategoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Changes an asset category: only the fields sent change.</summary>
public sealed record UpdateCategoryCommand : CategoryFields, ICommand<AssetCategoryDto>, ITransactionalRequest
{
    /// <summary>Gets the category.</summary>
    public Guid Id { get; init; }
}
