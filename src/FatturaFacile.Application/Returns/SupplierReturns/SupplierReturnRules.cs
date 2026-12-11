// <copyright file="SupplierReturnRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// The rules of the body of a return to the supplier (Laravel "SupplierReturnRequest").
/// </summary>
public static class SupplierReturnRules
{
    /// <summary>The most lines a return can have.</summary>
    public const int MaxLines = 200;

    /// <summary>
    /// Checks the fields of a return.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The body.</param>
    /// <param name="presence">Whether the supplier and the lines must be sent ("required") or only filled when sent ("sometimes|required").</param>
    public static void Check(ICollection<ValidationFailure> failures, ISupplierReturnBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "supplier_id", body.SupplierId, presence);
        _ = ContractRules.Filled(failures, "warehouse_id", body.WarehouseId, Presence.Optional);
        _ = ContractRules.Filled(failures, "rma_id", body.RmaId, Presence.Optional);
        ContractRules.Text(failures, "reason_code", body.ReasonCode, Presence.Optional, ReturnReasonCode.CodeMaxLength);
        ContractRules.Text(failures, "carrier", body.Carrier, Presence.Optional, SupplierReturn.TransportMaxLength);
        ContractRules.Text(failures, "tracking_number", body.TrackingNumber, Presence.Optional, SupplierReturn.TransportMaxLength);
        Currency(failures, body.Currency);
        ContractRules.Amount(failures, "credit_expected", body.CreditExpected, Presence.Optional, 0m, SupplierReturn.MaxCredit);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, SupplierReturn.NotesMaxLength);
        Lines(failures, body.Lines, presence);
    }

    private static void Currency(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        if (value.Value is { } code && code.Length != SupplierReturn.CurrencyLength)
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }
    }

    private static void Lines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<SupplierReturnLineInput>?> input, Presence presence)
    {
        if (!input.HasValue && presence != Presence.Required)
        {
            return;
        }

        var rows = input.Value;
        if (rows is null)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (rows.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
            return;
        }

        if (rows.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            Line(failures, rows[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private static void Line(ICollection<ValidationFailure> failures, SupplierReturnLineInput row, string prefix)
    {
        _ = ContractRules.Filled(failures, prefix + "product_id", row.ProductId, Presence.Required);
        ContractRules.Text(failures, prefix + "description", row.Description, Presence.Optional, SupplierReturnLine.DescriptionMaxLength);
        ContractRules.Amount(failures, prefix + "quantity", row.Quantity, Presence.Required, 0m, SupplierReturnLine.MaxQuantity, minExclusive: true);
        ContractRules.Amount(failures, prefix + "unit_cost", row.UnitCost, Presence.Optional, 0m, SupplierReturnLine.MaxUnitCost);
        _ = ContractRules.Filled(failures, prefix + "goods_receipt_item_id", row.GoodsReceiptItemId, Presence.Optional);
        _ = ContractRules.Filled(failures, prefix + "rma_line_id", row.RmaLineId, Presence.Optional);
        ContractRules.Text(failures, prefix + "serial_number", row.SerialNumber, Presence.Optional, SupplierReturnLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "lot_number", row.LotNumber, Presence.Optional, SupplierReturnLine.IdentifierMaxLength);
    }
}
