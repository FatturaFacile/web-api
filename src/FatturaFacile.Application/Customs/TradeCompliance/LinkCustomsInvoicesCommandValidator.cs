// <copyright file="LinkCustomsInvoicesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Validates <see cref="LinkCustomsInvoicesCommand"/>.</summary>
public sealed class LinkCustomsInvoicesCommandValidator : AbstractValidator<LinkCustomsInvoicesCommand>
{
    private const int Most = 200;

    /// <summary>Initializes a new instance of the <see cref="LinkCustomsInvoicesCommandValidator"/> class.</summary>
    public LinkCustomsInvoicesCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.InvoiceIds is not { Count: > 0 } ids)
            {
                CustomsChecks.Required(context, "invoice_ids");
                return;
            }

            if (ids.Count > Most)
            {
                context.AddFailure("invoice_ids", "The invoice ids field must not have more than 200 items.");
                return;
            }

            for (var index = 0; index < ids.Count; index++)
            {
                if (ids[index] is null)
                {
                    var field = string.Create(CultureInfo.InvariantCulture, $"invoice_ids.{index}");
                    context.AddFailure(field, $"The {field} field must be a valid UUID.");
                }
            }
        });
    }
}
