// <copyright file="PreviewDisposalQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="PreviewDisposalQuery"/> (Laravel "DisposeAssetRequest").</summary>
public sealed class PreviewDisposalQueryValidator : AbstractValidator<PreviewDisposalQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewDisposalQueryValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public PreviewDisposalQueryValidator(LifecycleReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((query, failures) => DisposalRules.Check(failures, query));
        this.CheckLookups((query, failures, cancellationToken) => lookups.CheckAsync(failures, query, cancellationToken));
    }
}
