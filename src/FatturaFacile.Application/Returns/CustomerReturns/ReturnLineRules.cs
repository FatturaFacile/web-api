// <copyright file="ReturnLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The rules shared by the bodies that carry the lines of a return (Laravel "CustomerReturnStoreRequest" and
/// "EligibilityCheckRequest").
/// </summary>
public static class ReturnLineRules
{
    /// <summary>The maximum length of the description of a line.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>The smallest quantity of a line: the quantity keeps four decimals.</summary>
    public const decimal MinQuantity = 0.0001m;

    /// <summary>
    /// Checks the photo addresses.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="urls">The addresses.</param>
    public static void PhotoUrls(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> urls)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var items = urls.Value;
        if (items is null)
        {
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (items[index].Length > ReturnPhotoUrls.MaxLength)
            {
                var key = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must not be greater than {ReturnPhotoUrls.MaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }

    /// <summary>
    /// Checks the lines of a body.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="input">The lines.</param>
    /// <param name="detailed">Whether the lines of a return are checked (otherwise those of an eligibility check).</param>
    public static void Lines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<CustomerReturnLineInput>?> input, bool detailed)
    {
        ArgumentNullException.ThrowIfNull(failures);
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

        if (rows.Count > CreateCustomerReturnCommand.MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {CreateCustomerReturnCommand.MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            Line(failures, rows[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", detailed);
        }
    }

    private static void Line(ICollection<ValidationFailure> failures, CustomerReturnLineInput row, string prefix, bool detailed)
    {
        _ = ContractRules.Filled(failures, prefix + "invoice_item_id", row.InvoiceItemId, Presence.Optional);
        _ = ContractRules.Filled(failures, prefix + "delivery_note_item_id", row.DeliveryNoteItemId, Presence.Optional);
        _ = ContractRules.Filled(failures, prefix + "product_id", row.ProductId, Presence.Optional);
        ContractRules.Amount(failures, prefix + "quantity", row.Quantity, Presence.Required, MinQuantity, CreateCustomerReturnCommand.MaxQuantity);
        if (!detailed)
        {
            return;
        }

        _ = ContractRules.Filled(failures, prefix + "sales_order_item_id", row.SalesOrderItemId, Presence.Optional);
        ContractRules.Text(failures, prefix + "description", row.Description, Presence.Optional, DescriptionMaxLength);
        ContractRules.Text(failures, prefix + "serial_number", row.SerialNumber, Presence.Optional, CustomerReturnLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "lot_number", row.LotNumber, Presence.Optional, CustomerReturnLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "reason_code", row.ReasonCode, Presence.Optional, ReturnReasonCode.CodeMaxLength);
        PhotoUrls(failures, prefix + "photo_urls", row.PhotoUrls);
    }
}
