// <copyright file="LookupRegistryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="LookupRegistryQuery"/>.</summary>
public sealed class LookupRegistryQueryValidator : AbstractValidator<LookupRegistryQuery>
{
    private static readonly string[] Scopes = ["auto", "ch", "it", "eu"];

    /// <summary>Initializes a new instance of the <see cref="LookupRegistryQueryValidator"/> class.</summary>
    public LookupRegistryQueryValidator()
    {
        _ = RuleFor(q => q.Q).NotEmpty().Length(3, 120).OverridePropertyName("q");
        _ = RuleFor(q => q.Scope).Must(s => s is null || Scopes.Contains(s, StringComparer.Ordinal)).OverridePropertyName("scope")
            .WithMessage("The selected scope is invalid.");
        _ = RuleFor(q => q.Country).Matches("^[A-Za-z]{2}$").When(q => q.Country is not null).OverridePropertyName("country");
        _ = RuleFor(q => q.Canton).Length(2, 30).When(q => q.Canton is not null).OverridePropertyName("canton");
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 25).When(q => q.Limit is not null).OverridePropertyName("limit");
    }
}
