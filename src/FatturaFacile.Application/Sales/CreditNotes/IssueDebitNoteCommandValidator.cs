// <copyright file="IssueDebitNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Validates <see cref="IssueDebitNoteCommand"/> with the rules of Laravel "IssueDebitNoteRequest": the lines follow the
/// invoice line rules and, on top of them, a debit line has a price above zero and a discount below 100.
/// </summary>
public sealed class IssueDebitNoteCommandValidator : AbstractValidator<IssueDebitNoteCommand>
{
    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDebitNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoice repository.</param>
    /// <param name="products">The product lookup.</param>
    public IssueDebitNoteCommandValidator(IRepository<Invoice> invoices, IProductLookup products)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(products);

        _ = RuleFor(c => c.OriginalInvoiceId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The original invoice id field is required.")
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected original invoice id is invalid.")
            .OverridePropertyName("original_invoice_id");

        _ = When(c => c.Date.Value is not null && c.DueDate.Value is not null, () =>
            RuleFor(c => c.DueDate.Value)
                .Must((command, dueDate) => dueDate >= command.Date.Value)
                .WithMessage("The due date field must be a date after or equal to date.")
                .OverridePropertyName("due_date"));

        _ = When(c => c.Notes.Value is not null, () =>
            RuleFor(c => c.Notes.Value)
                .MaximumLength(NotesMaxLength)
                .WithMessage("The notes field must not be greater than 2000 characters.")
                .OverridePropertyName("notes"));

        _ = RuleFor(c => c.Items.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The items field is required.")
            .Must(items => items!.Count > 0)
            .WithMessage("The items field must have at least 1 items.")
            .OverridePropertyName("items");
        _ = When(c => c.Items.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Items.Value).CustomAsync(async (items, context, cancellationToken) =>
            {
                await InvoiceLineChecks.ValidateAsync(items!, context, products, cancellationToken).ConfigureAwait(false);
                CheckDebitLines(items!, context);
            }));
    }

    private static void CheckDebitLines(IReadOnlyList<InvoiceLineInput> items, FluentValidation.ValidationContext<IssueDebitNoteCommand> context)
    {
        for (var index = 0; index < items.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            if (items[index].UnitPrice is { } price && price == 0m)
            {
                context.AddFailure(key + ".unit_price", $"The {key}.unit_price field must be greater than 0.");
            }

            if (items[index].DiscountPercentage is { } discount && discount == InvoiceLineChecks.MaxPercentage)
            {
                context.AddFailure(key + ".discount_percentage", $"The {key}.discount_percentage field must be less than 100.");
            }
        }
    }
}
