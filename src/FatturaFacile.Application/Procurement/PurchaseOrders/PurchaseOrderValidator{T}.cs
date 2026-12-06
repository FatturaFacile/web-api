// <copyright file="PurchaseOrderValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The rules of a purchase order request (Laravel "StorePurchaseOrderRequest" and "UpdatePurchaseOrderRequest"): on create
/// the supplier, the dates and the lines are required; on update the supplier, the number and the agreement are
/// prohibited and a field that is sent cannot be null unless the column is nullable. The business rules of the lines
/// (prices, agreement limits) are checked by the writer.
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class PurchaseOrderValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PurchaseOrderValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the request fields from the command.</param>
    /// <param name="suppliers">The suppliers of the tenant.</param>
    /// <param name="contracts">The agreements of the tenant.</param>
    /// <param name="requisitions">The requisitions of the tenant.</param>
    /// <param name="creating"><see langword="true"/> for the create rules, <see langword="false"/> for the update rules.</param>
    protected PurchaseOrderValidator(Func<T, PurchaseOrderInput> read, IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts, IRepository<PurchaseRequisition> requisitions, bool creating)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(contracts);
        ArgumentNullException.ThrowIfNull(requisitions);
        Identity(read, suppliers, contracts, requisitions, creating);
        Dates(read, creating);
        Exchange(read, creating);
        Terms(read);
        Lines(read, creating);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static bool IsFilled(string? value) => !string.IsNullOrEmpty(value);

    private void Identity(Func<T, PurchaseOrderInput> read, IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts, IRepository<PurchaseRequisition> requisitions, bool creating)
    {
        _ = RuleFor(r => read(r).PoNumber.Value)
            .Must(value => !IsFilled(value))
            .WithMessage("The po number field is prohibited.")
            .OverridePropertyName("po_number");
        if (creating)
        {
            _ = RuleFor(r => read(r).SupplierId.Value)
                .NotNull()
                .WithMessage("The supplier id field is required.")
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierId.Value)
                .MustAsync(async (id, cancellationToken) => await suppliers.AnyAsync(s => s.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected supplier id is invalid.")
                .When(r => read(r).SupplierId.Value is not null)
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierContractId.Value)
                .MustAsync(async (id, cancellationToken) => await contracts.AnyAsync(c => c.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected supplier contract id is invalid.")
                .When(r => read(r).SupplierContractId.Value is not null)
                .OverridePropertyName("supplier_contract_id");
            _ = RuleFor(r => read(r).PurchaseRequisitionId.Value)
                .MustAsync(async (id, cancellationToken) => await requisitions.AnyAsync(p => p.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected purchase requisition id is invalid.")
                .When(r => read(r).PurchaseRequisitionId.Value is not null)
                .OverridePropertyName("purchase_requisition_id");
            _ = RuleFor(r => read(r).OrderType.Value)
                .Must(PurchaseOrderTypes.IsValid)
                .WithMessage("The selected order type is invalid.")
                .When(r => !string.IsNullOrWhiteSpace(read(r).OrderType.Value))
                .OverridePropertyName("order_type");
        }
        else
        {
            _ = RuleFor(r => read(r).SupplierId.Value)
                .Null()
                .WithMessage("The supplier id field is prohibited.")
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierContractId.Value)
                .Null()
                .WithMessage("The supplier contract id field is prohibited.")
                .OverridePropertyName("supplier_contract_id");
        }
    }

    private void Dates(Func<T, PurchaseOrderInput> read, bool creating)
    {
        Day(r => read(r).OrderDate, "order_date", creating);
        Day(r => read(r).ExpectedDeliveryDate, "expected_delivery_date", creating);
        if (creating)
        {
            _ = RuleFor(r => read(r).ExpectedDeliveryDate.Value)
                .Must((request, expected) => expected is null || read(request).OrderDate.Value is not { } order || expected >= order)
                .WithMessage("The expected delivery date field must be a date after or equal to order date.")
                .OverridePropertyName("expected_delivery_date");
        }
    }

    private void Day(Func<T, Optional<DateOnly?>> field, string name, bool creating)
    {
        _ = RuleFor(r => field(r).Value)
            .NotNull()
            .WithMessage(creating ? $"The {Label(name)} field is required." : $"The {Label(name)} field must match the format Y-m-d.")
            .When(r => creating || field(r).HasValue)
            .OverridePropertyName(name);
    }

    private void Exchange(Func<T, PurchaseOrderInput> read, bool creating)
    {
        _ = RuleFor(r => read(r).Currency.Value)
            .Must(value => value?.Length == SupplierContract.CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(r => creating ? !string.IsNullOrWhiteSpace(read(r).Currency.Value) : read(r).Currency.HasValue)
            .OverridePropertyName("currency");
        _ = RuleFor(r => read(r).ExchangeRate.Value)
            .Must(value => value is { } rate && rate > 0m)
            .WithMessage("The exchange rate field must be greater than 0.")
            .When(r => creating ? read(r).ExchangeRate.Value is not null : read(r).ExchangeRate.HasValue)
            .OverridePropertyName("exchange_rate");
        _ = RuleFor(r => read(r).ExchangeRate.Value)
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, PurchaseOrder.ExchangeRateScale))
            .WithMessage("The exchange rate field must have 0-6 decimal places.")
            .When(r => read(r).ExchangeRate.Value is not null)
            .OverridePropertyName("exchange_rate");
        _ = RuleFor(r => read(r).ExchangeRateSource.Value)
            .Must(PurchaseOrderExchangeSources.IsValid)
            .WithMessage("The selected exchange rate source is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).ExchangeRateSource.Value))
            .OverridePropertyName("exchange_rate_source");
    }

    private void Terms(Func<T, PurchaseOrderInput> read)
    {
        _ = RuleFor(r => read(r).PaymentTermsCode.Value)
            .MaximumLength(PurchaseOrder.PaymentTermsCodeMaxLength)
            .WithMessage("The payment terms code field must not be greater than 50 characters.")
            .OverridePropertyName("payment_terms_code");
        _ = RuleFor(r => read(r).Incoterms.Value)
            .Must(Incoterms.IsValid)
            .WithMessage("The selected incoterms is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Incoterms.Value))
            .OverridePropertyName("incoterms");
        _ = RuleFor(r => read(r).Notes.Value)
            .MaximumLength(PurchaseOrder.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }

    private void Lines(Func<T, PurchaseOrderInput> read, bool creating)
    {
        _ = RuleFor(r => read(r).Lines.Value)
            .NotNull()
            .WithMessage(creating ? "The lines field is required." : "The lines field must be an array.")
            .When(r => creating || read(r).Lines.HasValue)
            .OverridePropertyName("lines");
        _ = RuleFor(r => read(r).Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(r => read(r).Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = When(r => read(r).Lines.Value is { Count: > 0 }, () =>
            RuleFor(r => read(r).Lines.Value).Custom((lines, context) => PurchaseOrderLineValidation.Validate(lines!, context)));
    }
}
