// <copyright file="CreateCategoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Creates an asset category.</summary>
public sealed record CreateCategoryCommand : CategoryFields, ICommand<AssetCategoryDto>, ITransactionalRequest;
