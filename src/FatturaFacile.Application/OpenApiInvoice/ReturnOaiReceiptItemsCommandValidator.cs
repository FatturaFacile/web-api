// <copyright file="ReturnOaiReceiptItemsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="ReturnOaiReceiptItemsCommand"/>.</summary>
public sealed class ReturnOaiReceiptItemsCommandValidator : AbstractValidator<ReturnOaiReceiptItemsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReturnOaiReceiptItemsCommandValidator"/> class.</summary>
    public ReturnOaiReceiptItemsCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            var values = new OaiReceiptRules((path, message) => context.AddFailure(path, message));
            var numericIds = string.Equals(OaiReceiptKinds.FromSegment(context.InstanceToValidate.Segment), OaiReceiptKinds.EReceipt, StringComparison.Ordinal);
            var items = rules.Rows(body, "items", "items", required: true);
            if (items.Count > 500)
            {
                context.AddFailure("items", "The items field must not have more than 500 items.");
            }

            foreach (var (item, path) in items)
            {
                var id = OaiText.Read(item, "id");
                if (string.IsNullOrWhiteSpace(id))
                {
                    context.AddFailure(path + ".id", $"The {path}.id field is required.");
                }
                else if (numericIds && !long.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                {
                    context.AddFailure(path + ".id", $"The {path}.id field must be an integer.");
                }

                values.Positive(item, "quantity", path + ".quantity");
            }

            rules.Text(body, "cashier_id", "cashier_id", 80, required: false);
            rules.Text(body, "store_id", "store_id", 80, required: false);
            rules.Text(body, "cr_id", "cr_id", 80, required: false);
        });
    }
}
