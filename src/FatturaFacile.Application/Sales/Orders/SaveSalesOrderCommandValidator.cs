// <copyright file="SaveSalesOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="SaveSalesOrderCommand"/> with the rules of Laravel "StoreSalesOrderRequest": full validation on
/// create, "sometimes" on update.
/// </summary>
public sealed class SaveSalesOrderCommandValidator : OptionalFieldValidator<SaveSalesOrderCommand>
{
    private const int CurrencyLength = 3;

    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveSalesOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    public SaveSalesOrderCommandValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        _contacts = contacts;
        _products = products;

        AddContactRules();
        AddHeaderRules();
        AddItemRules();
    }

    private static bool IsCreate(SaveSalesOrderCommand command) => command.Id is null;

    private static bool Applies(SaveSalesOrderCommand command, bool present) => IsCreate(command) || present;

    private static string Missing(SaveSalesOrderCommand command, string field, string invalid) =>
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
        Text(c => c.Notes, "notes", SalesOrder.NotesMaxLength);
        Text(c => c.IncotermPlace, "incoterm_place", SalesOrder.IncotermPlaceMaxLength);
        _ = RuleFor(c => c.Incoterm.Value)
            .Must(Incoterms.IsValid)
            .WithMessage("The selected incoterm is invalid.")
            .When(c => c.Incoterm.Value is not null)
            .OverridePropertyName("incoterm");
        _ = RuleFor(c => c.Status.Value)
            .Must(status => status is not null && SalesOrderStatus.Manual.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(c => c.Status.HasValue)
            .OverridePropertyName("status");
        _ = RuleFor(c => c.DueDate.Value)
            .Must((command, dueDate) => command.Date.Value is not { } date || dueDate >= date)
            .WithMessage("The due date field must be a date after or equal to date.")
            .When(c => c.DueDate.Value is not null)
            .OverridePropertyName("due_date");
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
                SalesOrderLineChecks.ValidateAsync(items!, context, _products, cancellationToken)));
    }
}
