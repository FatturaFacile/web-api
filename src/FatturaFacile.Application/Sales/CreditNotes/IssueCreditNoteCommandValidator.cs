// <copyright file="IssueCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Validates <see cref="IssueCreditNoteCommand"/> with the rules of Laravel "IssueCreditNoteRequest".
/// </summary>
public sealed class IssueCreditNoteCommandValidator : AbstractValidator<IssueCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IssueCreditNoteCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoice repository.</param>
    /// <param name="products">The product lookup.</param>
    public IssueCreditNoteCommandValidator(IRepository<Invoice> invoices, IProductLookup products)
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

        _ = RuleFor(c => c.Items.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The items field is required.")
            .Must(items => items!.Count > 0)
            .WithMessage("The items field must have at least 1 items.")
            .OverridePropertyName("items");
        _ = When(c => c.Items.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Items.Value).CustomAsync((items, context, cancellationToken) =>
                InvoiceLineChecks.ValidateAsync(items!, context, products, cancellationToken)));
    }
}
