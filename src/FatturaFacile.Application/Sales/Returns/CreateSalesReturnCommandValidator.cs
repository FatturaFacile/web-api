// <copyright file="CreateSalesReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Validates <see cref="CreateSalesReturnCommand"/> with the rules of Laravel "StoreSalesReturnRequest".
/// </summary>
public sealed class CreateSalesReturnCommandValidator : AbstractValidator<CreateSalesReturnCommand>
{
    /// <summary>
    /// The maximum number of lines of a return.
    /// </summary>
    public const int MaxItems = 500;

    private readonly IRepository<DeliveryNote> _notes;
    private readonly IRepository<Invoice> _invoices;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSalesReturnCommandValidator"/> class.
    /// </summary>
    /// <param name="notes">The delivery note repository.</param>
    /// <param name="invoices">The invoice repository.</param>
    /// <param name="warehouses">The warehouse repository.</param>
    public CreateSalesReturnCommandValidator(IRepository<DeliveryNote> notes, IRepository<Invoice> invoices, IRepository<Warehouse> warehouses)
    {
        _notes = notes;
        _invoices = invoices;

        _ = When(c => c.InvoiceId.Value is null, () =>
            RuleFor(c => c.DeliveryNoteId.Value)
                .NotNull()
                .WithMessage("The delivery note id field is required when invoice id is not present.")
                .OverridePropertyName("delivery_note_id"));
        _ = When(c => c.DeliveryNoteId.Value is not null, () =>
            RuleFor(c => c.DeliveryNoteId.Value)
                .MustAsync(async (id, cancellationToken) => await _notes.AnyAsync(n => n.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected delivery note id is invalid.")
                .OverridePropertyName("delivery_note_id"));

        _ = When(c => c.DeliveryNoteId.Value is null, () =>
            RuleFor(c => c.InvoiceId.Value)
                .NotNull()
                .WithMessage("The invoice id field is required when delivery note id is not present.")
                .OverridePropertyName("invoice_id"));
        _ = When(c => c.InvoiceId.Value is not null, () =>
            RuleFor(c => c.InvoiceId.Value)
                .MustAsync(async (id, cancellationToken) => await _invoices.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected invoice id is invalid.")
                .OverridePropertyName("invoice_id"));

        _ = RuleFor(c => c.WarehouseId.Value).MustBeTenantWarehouse(warehouses);

        _ = RuleFor(c => c.Reason.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MaximumLength(SalesReturn.ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");

        _ = When(c => c.Notes.Value is not null, () =>
            RuleFor(c => c.Notes.Value)
                .MaximumLength(SalesReturn.NotesMaxLength)
                .WithMessage("The notes field must not be greater than 2000 characters.")
                .OverridePropertyName("notes"));

        _ = RuleFor(c => c.Items.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The items field is required.")
            .Must(items => items!.Count > 0)
            .WithMessage("The items field must have at least 1 items.")
            .Must(items => items!.Count <= MaxItems)
            .WithMessage("The items field must not have more than 500 items.")
            .OverridePropertyName("items");
        _ = When(c => c.Items.Value is not null, () =>
            RuleFor(c => c.Items.Value).Custom(ValidateItems));
    }

    private static void ValidateItems(IReadOnlyList<SalesReturnLineInput>? items, ValidationContext<CreateSalesReturnCommand> context)
    {
        for (var index = 0; index < items!.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            var item = items[index];
            if (item.DeliveryNoteItemId is null && item.InvoiceItemId is null)
            {
                context.AddFailure(key + ".delivery_note_item_id", $"The {key}.delivery_note_item_id field is required when {key}.invoice_item_id is not present.");
                context.AddFailure(key + ".invoice_item_id", $"The {key}.invoice_item_id field is required when {key}.delivery_note_item_id is not present.");
            }

            if (item.Quantity is not { } quantity)
            {
                context.AddFailure(key + ".quantity", $"The {key}.quantity field is required.");
            }
            else if (quantity <= 0)
            {
                context.AddFailure(key + ".quantity", $"The {key}.quantity field must be greater than 0.");
            }
            else if (decimal.Round(quantity, 4, MidpointRounding.AwayFromZero) != quantity)
            {
                context.AddFailure(key + ".quantity", $"The {key}.quantity field must have 0-4 decimal places.");
            }

            if (item.Condition is not null && !SalesReturnConditions.IsValid(item.Condition))
            {
                context.AddFailure(key + ".condition", $"The selected {key}.condition is invalid.");
            }
        }
    }
}
