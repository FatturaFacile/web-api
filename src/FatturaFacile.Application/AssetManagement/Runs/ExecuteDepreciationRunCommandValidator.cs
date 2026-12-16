// <copyright file="ExecuteDepreciationRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Validates <see cref="ExecuteDepreciationRunCommand"/> (Laravel "RunDepreciationRequest").</summary>
public sealed class ExecuteDepreciationRunCommandValidator : AbstractValidator<ExecuteDepreciationRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteDepreciationRunCommandValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    /// <param name="categories">The categories.</param>
    public ExecuteDepreciationRunCommandValidator(IRepository<ManagedAsset> assets, IRepository<AssetCategory> categories)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(categories);
        this.Check((command, failures) => DepreciationRunRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => DepreciationRunRules.CheckLookupsAsync(failures, command, assets, categories, cancellationToken));
    }
}
