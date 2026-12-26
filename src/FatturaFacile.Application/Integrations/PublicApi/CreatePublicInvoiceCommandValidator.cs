// <copyright file="CreatePublicInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Validates <see cref="CreatePublicInvoiceCommand"/>; the customer must belong to the tenant of the key.</summary>
public sealed class CreatePublicInvoiceCommandValidator : AbstractValidator<CreatePublicInvoiceCommand>
{
    private const int MaxLines = 100;
    private const int DescriptionMaxLength = 255;
    private const int NotesMaxLength = 2000;
    private const int CurrencyLength = 3;
    private const decimal MinimumQuantity = 0.0001m;
    private const decimal MaximumAmount = 999_999_999m;
    private const decimal MaximumPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="CreatePublicInvoiceCommandValidator"/> class.</summary>
    /// <param name="contacts">The customers.</param>
    public CreatePublicInvoiceCommandValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(c => c.ClientId).NotNull().WithMessage("The client id field is required.").OverridePropertyName("client_id");
        _ = When(c => c.ClientId is not null, () =>
            RuleFor(c => c.ClientId)
                .MustAsync((id, cancellationToken) => contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected client id is invalid.")
                .OverridePropertyName("client_id"));
        _ = RuleFor(c => c.InvoiceType).Must(t => t is null || string.Equals(t, InvoiceTypes.Standard, StringComparison.Ordinal) || string.Equals(t, InvoiceTypes.Proforma, StringComparison.Ordinal))
            .WithMessage("The selected invoice type is invalid.").OverridePropertyName("invoice_type");
        _ = RuleFor(c => c.DueDate).Must((c, due) => due is null || c.Date is not { } date || due >= date)
            .WithMessage("The due date field must be a date after or equal to date.").OverridePropertyName("due_date");
        _ = RuleFor(c => c.Currency).Must(v => v is null || (v.Length == CurrencyLength && v.All(char.IsAsciiLetter)))
            .WithMessage("The currency field must be 3 characters.").OverridePropertyName("currency");
        _ = RuleFor(c => c.Notes).MaximumLength(NotesMaxLength).WithMessage("The notes field is too long.").OverridePropertyName("notes");
        _ = RuleFor(c => c.Lines).Must(l => l is { Count: > 0 and <= MaxLines })
            .WithMessage("The lines field must have between 1 and 100 items.").OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines).Custom((lines, context) =>
        {
            if (lines is not { Count: > 0 and <= MaxLines })
            {
                return;
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                if (line is null)
                {
                    context.AddFailure(prefix + "description", "The description field is required.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(line.Description) || line.Description.Length > DescriptionMaxLength)
                {
                    context.AddFailure(prefix + "description", "The description field is required and at most 255 characters.");
                }

                Range(context, prefix + "quantity", line.Quantity, MinimumQuantity, MaximumAmount, required: true);
                Range(context, prefix + "unit_price", line.UnitPrice, 0m, MaximumAmount, required: true);
                Range(context, prefix + "tax_rate", line.TaxRate, 0m, MaximumPercent, required: true);
                Range(context, prefix + "discount_percentage", line.DiscountPercentage, 0m, MaximumPercent, required: false);
            }
        });
    }

    private static void Range(ValidationContext<CreatePublicInvoiceCommand> context, string field, decimal? value, decimal minimum, decimal maximum, bool required)
    {
        if (value is null ? required : value < minimum || value > maximum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field} field must be between {minimum} and {maximum}."));
        }
    }
}
