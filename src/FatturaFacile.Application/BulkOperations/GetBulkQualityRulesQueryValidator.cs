// <copyright file="GetBulkQualityRulesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="GetBulkQualityRulesQuery"/>.</summary>
public sealed class GetBulkQualityRulesQueryValidator : AbstractValidator<GetBulkQualityRulesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBulkQualityRulesQueryValidator"/> class.</summary>
    public GetBulkQualityRulesQueryValidator()
    {
        _ = RuleFor(q => q.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
    }
}
