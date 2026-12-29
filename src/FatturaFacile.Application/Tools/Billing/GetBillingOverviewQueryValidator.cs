// <copyright file="GetBillingOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Validates <see cref="GetBillingOverviewQuery"/>.</summary>
public sealed class GetBillingOverviewQueryValidator : AbstractValidator<GetBillingOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBillingOverviewQueryValidator"/> class.</summary>
    public GetBillingOverviewQueryValidator()
    {
        _ = RuleFor(q => q.Tool).Must(BillingTools.IsKnown).OverridePropertyName("tool");
    }
}
