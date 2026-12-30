// <copyright file="SaveCustomsTariffGridCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Validates <see cref="SaveCustomsTariffGridCommand"/>.</summary>
public sealed class SaveCustomsTariffGridCommandValidator : AbstractValidator<SaveCustomsTariffGridCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCustomsTariffGridCommandValidator"/> class.</summary>
    public SaveCustomsTariffGridCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var create = command.Id is null;
            if ((create || command.Name.HasValue) && string.IsNullOrWhiteSpace(command.Name.Value))
            {
                CustomsChecks.Required(context, "name");
            }

            if ((create || command.ServiceType.HasValue) && string.IsNullOrWhiteSpace(command.ServiceType.Value))
            {
                CustomsChecks.Required(context, "service_type");
            }

            if ((create || command.Currency.HasValue) && string.IsNullOrWhiteSpace(command.Currency.Value))
            {
                CustomsChecks.Required(context, "currency");
            }

            CustomsChecks.Text(context, "name", command.Name, 120);
            CustomsChecks.Text(context, "service_type", command.ServiceType, 40);
            if (command.Currency.Value is { Length: not 3 })
            {
                context.AddFailure("currency", "The currency field must be 3 characters.");
            }

            if (command.IsActive.HasValue && command.IsActive.Value is null)
            {
                CustomsChecks.Required(context, "is_active");
            }
        });
    }
}
