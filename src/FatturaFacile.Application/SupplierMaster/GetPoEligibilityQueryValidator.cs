// <copyright file="GetPoEligibilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the eligibility query.</summary>
public sealed class GetPoEligibilityQueryValidator : AbstractValidator<GetPoEligibilityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPoEligibilityQueryValidator"/> class.</summary>
    public GetPoEligibilityQueryValidator()
    {
        _ = RuleFor(q => q.Stage).Must(s => s is null || SupplierMasterRules.Stages.Contains(s, StringComparer.Ordinal)).OverridePropertyName("stage");
    }
}
