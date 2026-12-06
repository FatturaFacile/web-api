// <copyright file="SavePurchaseOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Validates <see cref="SavePurchaseOrderCommand"/> with the rules of Laravel "StorePurchaseOrderRequest": full validation
/// on create, "sometimes" on update.
/// </summary>
public sealed class SavePurchaseOrderCommandValidator : OptionalFieldValidator<SavePurchaseOrderCommand>
{
    private const int CurrencyLength = 3;

    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="SavePurchaseOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    public SavePurchaseOrderCommandValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        _contacts = contacts;
        _products = products;

        AddSupplierRules();
        AddHeaderRules();
        AddItemRules();
    }

    private static bool IsCreate(SavePurchaseOrderCommand command) => command.Id is null;

    private static bool Applies(SavePurchaseOrderCommand command, bool present) => IsCreate(command) || present;

    private static string Missing(SavePurchaseOrderCommand command, string field, string invalid) =>
        IsCreate(command) ? $"The {Label(field)} field is required." : invalid;

    private void AddSupplierRules()
    {
        _ = RuleFor(c => c.SupplierId.Value)
            .NotNull()
            .WithMessage(c => Missing(c, "supplier_id", "The supplier id field must be a valid UUID."))
            .When(c => Applies(c, c.SupplierId.HasValue))
            .OverridePropertyName("supplier_id");
        _ = When(c => c.SupplierId.Value is not null, () =>
            RuleFor(c => c.SupplierId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(
                    contact => contact.Id == id && (contact.Type == ContactTypes.Supplier || contact.Type == ContactTypes.Both),
                    cancellationToken))
                .WithMessage("The selected supplier id is invalid.")
                .OverridePropertyName("supplier_id"));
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
        Text(c => c.Notes, "notes", PurchaseOrder.NotesMaxLength);
        _ = RuleFor(c => c.DeliveryDueDate.Value)
            .Must((command, dueDate) => command.Date.Value is not { } date || dueDate >= date)
            .WithMessage("The delivery due date field must be a date after or equal to date.")
            .When(c => c.DeliveryDueDate.Value is not null)
            .OverridePropertyName("delivery_due_date");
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
                PurchaseOrderLineChecks.ValidateAsync(items!, context, _products, cancellationToken)));
    }
}
