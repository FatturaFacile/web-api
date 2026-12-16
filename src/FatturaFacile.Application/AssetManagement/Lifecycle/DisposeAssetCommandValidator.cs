// <copyright file="DisposeAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="DisposeAssetCommand"/> (Laravel "DisposeAssetRequest").</summary>
public sealed class DisposeAssetCommandValidator : AbstractValidator<DisposeAssetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DisposeAssetCommandValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public DisposeAssetCommandValidator(LifecycleReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => DisposalRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
