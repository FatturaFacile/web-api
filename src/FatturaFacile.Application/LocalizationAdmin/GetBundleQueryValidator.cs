// <copyright file="GetBundleQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="GetBundleQuery"/>.</summary>
public sealed class GetBundleQueryValidator : AbstractValidator<GetBundleQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetBundleQueryValidator"/> class.
    /// </summary>
    public GetBundleQueryValidator()
    {
        _ = RuleFor(q => q.SinceVersion).MaximumLength(66);
        _ = RuleFor(q => q.SinceTimestamp).MaximumLength(40);
    }
}
