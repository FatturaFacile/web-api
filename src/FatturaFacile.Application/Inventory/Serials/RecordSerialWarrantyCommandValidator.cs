// <copyright file="RecordSerialWarrantyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="RecordSerialWarrantyCommand"/>.
/// </summary>
public sealed class RecordSerialWarrantyCommandValidator : AbstractValidator<RecordSerialWarrantyCommand>
{
    private const int MaxValueDecimals = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordSerialWarrantyCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="serials">The serial numbers.</param>
    public RecordSerialWarrantyCommandValidator(IRepository<Contact> contacts, IRepository<StockSerialNumber> serials)
    {
        // An unknown serial number answers 404 before its body is judged: the handler raises it
        _ = WhenAsync(
            (command, cancellationToken) => serials.AnyAsync(serial => serial.Id == command.Id, cancellationToken),
            () =>
            {
                this.Required(c => c.ContactId.Value, "contact_id");
                this.Exists(c => c.ContactId.Value, "contact_id", contacts);
                this.Between(c => c.PurchaseValue.Value, "purchase_value", min: 0m, max: null);
                _ = RuleFor(c => c.PurchaseValue.Value)
                    .Must(v => v is null || decimal.Round(v.Value, MaxValueDecimals, MidpointRounding.AwayFromZero) == v.Value)
                    .WithMessage($"The {InventoryRules.Label("purchase_value")} field must have 0-{MaxValueDecimals} decimal places.")
                    .OverridePropertyName("purchase_value");
                _ = RuleFor(c => c.PurchaseCurrency.Value)
                    .Must(v => v is null || v.Length == CreateStockSerialCommandValidator.CurrencyLength)
                    .WithMessage($"The {InventoryRules.Label("purchase_currency")} field must be {CreateStockSerialCommandValidator.CurrencyLength} characters.")
                    .OverridePropertyName("purchase_currency");
                _ = RuleFor(c => c.PurchaseCurrency.Value)
                    .Must((command, currency) => command.PurchaseValue.Value is null || !string.IsNullOrEmpty(currency))
                    .WithMessage($"The {InventoryRules.Label("purchase_currency")} field is required when purchase value is present.")
                    .OverridePropertyName("purchase_currency");
                this.Required(c => c.WarrantyStartDate.Value, "warranty_start_date");
                this.Required(c => c.WarrantyEndDate.Value, "warranty_end_date");
                _ = RuleFor(c => c.WarrantyEndDate.Value)
                    .Must((command, end) => end is null || command.WarrantyStartDate.Value is not { } start || end.Value >= start)
                    .WithMessage($"The {InventoryRules.Label("warranty_end_date")} field must be a date after or equal to warranty start date.")
                    .OverridePropertyName("warranty_end_date");
                this.MaxLength(c => c.WarrantyTerms.Value, "warranty_terms", StockSerialRules.TextMaxLength);
            });
    }
}
