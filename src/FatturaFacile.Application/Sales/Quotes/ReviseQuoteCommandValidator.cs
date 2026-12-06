// <copyright file="ReviseQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validates <see cref="ReviseQuoteCommand"/> with the rules of Laravel "ReviseQuoteRequest".
/// </summary>
public sealed class ReviseQuoteCommandValidator : OptionalFieldValidator<ReviseQuoteCommand>
{
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReviseQuoteCommandValidator"/> class.
    /// </summary>
    /// <param name="products">The product lookup.</param>
    public ReviseQuoteCommandValidator(IProductLookup products)
    {
        _products = products;

        Text(c => c.Notes, "notes", Quote.NotesMaxLength);
        Text(c => c.CustomText, "custom_text", Quote.CustomTextMaxLength);
        Text(c => c.RevisionNotes, "revision_notes", Quote.NotesMaxLength);
        _ = RuleFor(c => c.ValidUntil.Value)
            .Must((command, validUntil) => command.Date.Value is not { } date || validUntil >= date)
            .WithMessage("The valid until field must be a date after or equal to date.")
            .When(c => c.ValidUntil.Value is not null)
            .OverridePropertyName("valid_until");
        _ = RuleFor(c => c.Items.Value)
            .NotNull()
            .WithMessage("The items field must be an array.")
            .When(c => c.Items.HasValue)
            .OverridePropertyName("items");
        _ = RuleFor(c => c.Items.Value)
            .Must(items => items!.Count > 0)
            .WithMessage("The items field must have at least 1 items.")
            .When(c => c.Items.Value is not null)
            .OverridePropertyName("items");
        _ = When(c => c.Items.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Items.Value).CustomAsync((items, context, cancellationToken) =>
                QuoteLineChecks.ValidateAsync(items!, context, _products, cancellationToken)));
    }
}
