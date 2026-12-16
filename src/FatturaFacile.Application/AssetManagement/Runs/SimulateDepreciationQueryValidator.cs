// <copyright file="SimulateDepreciationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Validates <see cref="SimulateDepreciationQuery"/> (Laravel "RunDepreciationRequest").</summary>
public sealed class SimulateDepreciationQueryValidator : AbstractValidator<SimulateDepreciationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateDepreciationQueryValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="categories">The categories.</param>
    public SimulateDepreciationQueryValidator(IRepository<ManagedAsset> assets, IRepository<AssetCategory> categories)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(categories);
        this.Check((query, failures) => DepreciationRunRules.Check(failures, query));
        this.CheckLookups((query, failures, cancellationToken) => DepreciationRunRules.CheckLookupsAsync(failures, query, assets, categories, cancellationToken));
    }
}
