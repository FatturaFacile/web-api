// <copyright file="SaveQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validates <see cref="SaveQuoteCommand"/> with the rules of Laravel "StoreQuoteRequest": full validation on create,
/// "sometimes" on update.
/// </summary>
public sealed class SaveQuoteCommandValidator : OptionalFieldValidator<SaveQuoteCommand>
{
    private const int CurrencyLength = 3;

    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveQuoteCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    public SaveQuoteCommandValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        _contacts = contacts;
        _products = products;

        AddContactRules();
        AddHeaderRules();
        AddItemRules();
    }

    private static bool IsCreate(SaveQuoteCommand command) => command.Id is null;

    private static bool Applies(SaveQuoteCommand command, bool present) => IsCreate(command) || present;

    private static string Missing(SaveQuoteCommand command, string field, string invalid) =>
        IsCreate(command) ? $"The {Label(field)} field is required." : invalid;

    private void AddContactRules()
    {
        _ = RuleFor(c => c.ContactId.Value)
            .NotNull()
            .WithMessage(c => Missing(c, "contact_id", "The contact id field must be a valid UUID."))
            .When(c => Applies(c, c.ContactId.HasValue))
            .OverridePropertyName("contact_id");
        _ = When(c => c.ContactId.Value is not null, () =>
            RuleFor(c => c.ContactId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));
    }

    private void AddHeaderRules()
    {
        _ = RuleFor(c => c.Date.Value)
            .NotNull()
            .WithMessage(c => Missing(c, "date", "The date field must be a valid date."))
            .When(c => Applies(c, c.Date.HasValue))
            .OverridePropertyName("date");
        _ = RuleFor(c => c.Currency.Value)
            .NotEmpty()
            .WithMessage(c => Missing(c, "currency", "The currency field must be a string."))
            .When(c => Applies(c, c.Currency.HasValue))
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.Currency.Value)
            .Length(CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrEmpty(c.Currency.Value))
            .OverridePropertyName("currency");
        Text(c => c.Notes, "notes", Quote.NotesMaxLength);
        Text(c => c.CustomText, "custom_text", Quote.CustomTextMaxLength);
        Text(c => c.RevisionNotes, "revision_notes", Quote.NotesMaxLength);
        _ = RuleFor(c => c.Status.Value)
            .Must(status => status is not null && QuoteStatus.Manual.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(c => c.Status.HasValue)
            .OverridePropertyName("status");
        _ = RuleFor(c => c.AllowOptionalSelection.Value)
            .NotNull()
            .WithMessage("The allow optional selection field must be true or false.")
            .When(c => c.AllowOptionalSelection.HasValue)
            .OverridePropertyName("allow_optional_selection");
        _ = RuleFor(c => c.ValidUntil.Value)
            .Must((command, validUntil) => command.Date.Value is not { } date || validUntil >= date)
            .WithMessage("The valid until field must be a date after or equal to date.")
            .When(c => c.ValidUntil.Value is not null)
            .OverridePropertyName("valid_until");
    }

    private void AddItemRules()
    {
        _ = RuleFor(c => c.Items.Value)
            .NotNull()
            .WithMessage(c => Missing(c, "items", "The items field must be an array."))
            .When(c => Applies(c, c.Items.HasValue))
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
