// <copyright file="SaveCustomsServiceDiscountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Validates <see cref="SaveCustomsServiceDiscountCommand"/>.</summary>
public sealed class SaveCustomsServiceDiscountCommandValidator : AbstractValidator<SaveCustomsServiceDiscountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCustomsServiceDiscountCommandValidator"/> class.</summary>
    public SaveCustomsServiceDiscountCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ContactId.Value is null)
            {
                CustomsChecks.Required(context, "contact_id");
            }

            if (string.IsNullOrWhiteSpace(command.ServiceType.Value))
            {
                CustomsChecks.Required(context, "service_type");
            }

            CustomsChecks.Text(context, "service_type", command.ServiceType, 40);
            if (command.DiscountPercent.Value is null)
            {
                CustomsChecks.Required(context, "discount_percent");
            }

            CustomsChecks.Range(context, "discount_percent", command.DiscountPercent.Value, 0, 100);
        });
    }
}
