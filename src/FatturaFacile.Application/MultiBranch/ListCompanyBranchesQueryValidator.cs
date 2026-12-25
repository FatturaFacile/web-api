// <copyright file="ListCompanyBranchesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="ListCompanyBranchesQuery"/>.</summary>
public sealed class ListCompanyBranchesQueryValidator : AbstractValidator<ListCompanyBranchesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCompanyBranchesQueryValidator"/> class.</summary>
    public ListCompanyBranchesQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
        _ = RuleFor(q => q.BranchType)
            .Must(type => type is null || MultiBranchChecks.BranchTypes.Contains(type, StringComparer.Ordinal))
            .OverridePropertyName("branch_type")
            .WithMessage("The selected branch type is invalid.");
    }
}
