// <copyright file="CreateCustomsSpotQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Validates <see cref="CreateCustomsSpotQuoteCommand"/>.</summary>
public sealed class CreateCustomsSpotQuoteCommandValidator : AbstractValidator<CreateCustomsSpotQuoteCommand>
{
    private const int MaxLines = 500;
    private const decimal HighestQuantity = 999_999_999m;
    private const decimal HighestPrice = 9_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateCustomsSpotQuoteCommandValidator"/> class.</summary>
    public CreateCustomsSpotQuoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Lines.Value is not { Count: > 0 } lines)
            {
                CustomsChecks.Required(context, "lines");
                return;
            }

            if (lines.Count > MaxLines)
            {
                context.AddFailure("lines", string.Create(CultureInfo.InvariantCulture, $"The lines field must not have more than {MaxLines} items."));
                return;
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var key = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                if (string.IsNullOrWhiteSpace(line.Description))
                {
                    CustomsChecks.Required(context, key + "description");
                }

                CustomsChecks.Text(context, key + "description", new Optional<string?>(line.Description), 255);
                if (line.Quantity is null)
                {
                    CustomsChecks.Required(context, key + "quantity");
                }
                else if (Math.Round(line.Quantity.Value, 3, MidpointRounding.AwayFromZero) <= 0)
                {
                    context.AddFailure(key + "quantity", "The quantity field must be greater than 0.");
                }

                if (line.UnitPrice is null)
                {
                    CustomsChecks.Required(context, key + "unit_price");
                }

                CustomsChecks.Range(context, key + "quantity", line.Quantity, decimal.MinValue, HighestQuantity);
                CustomsChecks.Range(context, key + "unit_price", line.UnitPrice, 0, HighestPrice);
            }
        });
    }
}
