// <copyright file="SaveCrmTerritoryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Validates <see cref="SaveCrmTerritoryCommand"/>.</summary>
public sealed class SaveCrmTerritoryCommandValidator : AbstractValidator<SaveCrmTerritoryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmTerritoryCommandValidator"/> class.</summary>
    public SaveCrmTerritoryCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().When(c => c.Id is null).OverridePropertyName("code");
        _ = RuleFor(c => c.Code).MaximumLength(40).OverridePropertyName("code");
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Priority).InclusiveBetween(1, 9999).OverridePropertyName("priority");
        _ = RuleFor(c => c.Criteria.Value)
            .Must(v => Valid(v))
            .OverridePropertyName("criteria")
            .WithMessage("The criteria are not valid.");
    }

    private static bool Valid(CrmTerritoryCriteria? criteria) =>
        Within(criteria?.Countries, 2, 2) && Within(criteria?.Industries, 0, 100) && Within(criteria?.Tiers, 0, 30);

    private static bool Within(IReadOnlyList<string>? values, int shortest, int longest) =>
        values?.All(x => x.Length >= shortest && x.Length <= longest) != false;
}
