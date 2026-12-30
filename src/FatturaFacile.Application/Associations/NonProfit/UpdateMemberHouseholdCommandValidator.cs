// <copyright file="UpdateMemberHouseholdCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Validates <see cref="UpdateMemberHouseholdCommand"/>.</summary>
public sealed class UpdateMemberHouseholdCommandValidator : AbstractValidator<UpdateMemberHouseholdCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMemberHouseholdCommandValidator"/> class.</summary>
    public UpdateMemberHouseholdCommandValidator()
    {
        _ = RuleFor(x => x.IsHouseholdHead)
            .Must(v => !v.HasValue || v.Value is not null)
            .WithMessage("The value must be true or false.")
            .OverridePropertyName("is_household_head");
    }
}
