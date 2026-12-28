// <copyright file="AddCustomsDossierChargeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="AddCustomsDossierChargeCommand"/>.</summary>
public sealed class AddCustomsDossierChargeCommandValidator : AbstractValidator<AddCustomsDossierChargeCommand>
{
    private const decimal Highest = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="AddCustomsDossierChargeCommandValidator"/> class.</summary>
    public AddCustomsDossierChargeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Require(context, "kind", string.IsNullOrWhiteSpace(command.Kind.Value));
            Require(context, "category", string.IsNullOrWhiteSpace(command.Category.Value));
            Require(context, "description", string.IsNullOrWhiteSpace(command.Description.Value));
            Require(context, "amount", command.Amount.Value is null);
            if (command.Kind.Value is { Length: > 0 } kind && !CustomsChargeKinds.All.Contains(kind, StringComparer.Ordinal))
            {
                context.AddFailure("kind", "The selected kind is invalid.");
            }

            if (command.Category.Value is { Length: > 0 } category && !CustomsChargeCategories.All.Contains(category, StringComparer.Ordinal))
            {
                context.AddFailure("category", "The selected category is invalid.");
            }

            CustomsChecks.Text(context, "description", command.Description, 255);
            CustomsChecks.Range(context, "amount", command.Amount.Value, -Highest, Highest);
            CustomsChecks.Range(context, "tax_rate", command.TaxRate.Value, 0, 100);
        });
    }

    private static void Require(ValidationContext<AddCustomsDossierChargeCommand> context, string field, bool empty)
    {
        if (empty)
        {
            CustomsChecks.Required(context, field);
        }
    }
}
