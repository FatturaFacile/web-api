// <copyright file="RmaLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// The rules of the lines of a return authorisation (Laravel "RmaRequest" line rules).
/// </summary>
public static class RmaLineRules
{
    /// <summary>The most lines a return can have.</summary>
    public const int MaxLines = 200;

    /// <summary>The largest quantity of a line.</summary>
    public const decimal MaxQuantity = 99_999_999m;

    /// <summary>
    /// Checks the lines of a return.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="input">The lines.</param>
    /// <param name="presence">Whether the lines must be sent ("required") or only filled when sent ("sometimes|required").</param>
    public static void Lines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<RmaLineInput>?> input, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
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
            Line(failures, rows[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", presence);
        }
    }

    private static void Line(ICollection<ValidationFailure> failures, RmaLineInput row, string prefix, Presence presence)
    {
        var invoice = ContractRules.Filled(failures, prefix + "invoice_item_id", row.InvoiceItemId, Presence.Optional);
        var order = ContractRules.Filled(failures, prefix + "sales_order_item_id", row.SalesOrderItemId, Presence.Optional);
        if (!invoice && !order)
        {
            ContractRules.Add(failures, prefix + "invoice_item_id", "The invoice item id field is required when sales order item id is not present.");
            ContractRules.Add(failures, prefix + "sales_order_item_id", "The sales order item id field is required when invoice item id is not present.");
        }

        ContractRules.Amount(failures, prefix + "quantity", row.Quantity, presence, 0m, MaxQuantity, minExclusive: true);
        ContractRules.Text(failures, prefix + "serial_number", row.SerialNumber, Presence.Optional, RmaLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "lot_number", row.LotNumber, Presence.Optional, RmaLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "reason_code", row.ReasonCode, Presence.Optional, ReturnReasonCode.CodeMaxLength);
    }
}
