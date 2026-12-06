// <copyright file="CreateLandedCostCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Validates the creation of a landed cost (Laravel "StoreLandedCostRequest"): the supplier invoice, the supplier and the
/// receipts must belong to the tenant.
/// </summary>
public sealed class CreateLandedCostCommandValidator : AbstractValidator<CreateLandedCostCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateLandedCostCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The supplier invoices.</param>
    /// <param name="suppliers">The suppliers.</param>
    /// <param name="receipts">The goods receipts.</param>
    public CreateLandedCostCommandValidator(IRepository<PassiveInvoice> invoices, IRepository<Supplier> suppliers, IRepository<PurchaseReceipt> receipts)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(receipts);
        _ = RuleFor(c => c.Input).Custom((input, context) =>
        {
            Choice(input.CostType, LandedCostTypes.CostTypes, "cost_type", context);
            Choice(input.AllocationMethod, LandedCostTypes.Methods, "allocation_method", context);
            RequireAmount(input.Amount, context);
            if (input.Currency is { } currency && currency.Trim().Length != 3)
            {
                context.AddFailure("currency", "The currency field must be 3 characters.");
            }

            if (input.CostDate is null)
            {
                context.AddFailure("cost_date", "The cost date field is required.");
            }

            FulfilmentValidation.OptionalText(input.Description, "description", LandedCost.DescriptionMaxLength, context);
        });
        _ = RuleFor(c => c.Input.PassiveInvoiceId)
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected passive invoice id is invalid.")
            .When(c => c.Input.PassiveInvoiceId is not null)
            .OverridePropertyName("passive_invoice_id");
        _ = RuleFor(c => c.Input.SupplierId)
            .MustAsync(async (id, cancellationToken) => await suppliers.AnyAsync(s => s.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected supplier id is invalid.")
            .When(c => c.Input.SupplierId is not null)
            .OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.PurchaseReceiptIds).CustomAsync((ids, context, cancellationToken) => ReceiptsAsync(ids, receipts, context, cancellationToken));
    }

    private static void Choice<T>(string? value, IReadOnlyList<string> allowed, string field, ValidationContext<T> context)
    {
        var label = field.Replace('_', ' ');
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(field, $"The {label} field is required.");
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {label} is invalid.");
        }
    }

    private static void RequireAmount<T>(decimal? amount, ValidationContext<T> context)
    {
        if (amount is not { } value)
        {
            context.AddFailure("amount", "The amount field is required.");
        }
        else if (value <= 0m)
        {
            context.AddFailure("amount", "The amount field must be greater than 0.");
        }
        else if (!ProcurementInputs.HasAtMostTwoDecimals(value))
        {
            context.AddFailure("amount", "The amount field must have 0-2 decimal places.");
        }
    }

    private static async Task ReceiptsAsync(IReadOnlyList<string>? ids, IRepository<PurchaseReceipt> receipts, ValidationContext<CreateLandedCostCommand> context, CancellationToken cancellationToken)
    {
        if (ids is null || ids.Count == 0)
        {
            context.AddFailure("purchase_receipt_ids", "The purchase receipt ids field is required.");
            return;
        }

        for (var index = 0; index < ids.Count; index++)
        {
            var key = "purchase_receipt_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParse(ids[index].Trim(), out var id))
            {
                context.AddFailure(key, $"The {key} field must be a valid UUID.");
            }
            else if (!await receipts.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, $"The selected {key} is invalid.");
            }
        }
    }
}
