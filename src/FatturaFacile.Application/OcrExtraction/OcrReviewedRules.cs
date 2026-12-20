// <copyright file="OcrReviewedRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The rules a reviewed document has to follow, shared by the draft and the confirmation.</summary>
public static class OcrReviewedRules
{
    private const int MaxLines = 500;
    private const decimal TotalsTolerance = 0.05m;

    /// <summary>Checks a reviewed document.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="document">The document.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(OcrReviewedDocument? document, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (document is null)
        {
            context.AddFailure("header", "The header field is required.");
            context.AddFailure("lines", "The lines field is required.");
            return;
        }

        if (document.Category is { } category && !OcrDocumentCategories.All.Contains(category, StringComparer.Ordinal))
        {
            context.AddFailure("category", "The selected category is invalid.");
        }

        CheckIds(document.VendorId, "vendor_id", context);
        CheckIds(document.ExpenseCategoryId, "expense_category_id", context);
        CheckIds(document.RfqId, "rfq_id", context);
        CheckIds(document.WarehouseId, "warehouse_id", context);
        CheckHeader(document.Header, context);
        CheckLines(document.Lines, context);
        CheckIdList(document.PurchaseOrderIds, "purchase_order_ids", context);
        CheckIdList(document.GoodsReceiptIds, "goods_receipt_ids", context);
        if (document.MatchOverrideReason is { Length: > 500 })
        {
            context.AddFailure("match_override_reason", "The match override reason field must not be greater than 500 characters.");
        }
    }

    /// <summary>Checks that the net amount and the VAT add up to the gross amount, to the cent.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="totals">The totals.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckTotals<T>(OcrReviewedTotals? totals, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (totals is { Net: { } net, Vat: { } vat, Gross: { } gross } && Math.Abs(net + vat - gross) > TotalsTolerance)
        {
            context.AddFailure("totals.gross", "The totals gross field must be the sum of the net amount and the VAT.");
        }
    }

    private static void CheckHeader<T>(OcrReviewedHeader? header, ValidationContext<T> context)
    {
        if (header is null)
        {
            context.AddFailure("header", "The header field is required.");
            return;
        }

        if (header.Number is { Length: > 100 })
        {
            context.AddFailure("header.number", "The header number field must not be greater than 100 characters.");
        }

        if (header.IssueDate is null)
        {
            context.AddFailure("header.issue_date", "The header issue date field is required.");
        }

        if (header.Currency is not { Length: 3 })
        {
            context.AddFailure("header.currency", header.Currency is null ? "The header currency field is required." : "The header currency field must be 3 characters.");
        }

        if (header.QrReference is { Length: > 50 })
        {
            context.AddFailure("header.qr_reference", "The header qr reference field must not be greater than 50 characters.");
        }
    }

    private static void CheckLines<T>(IReadOnlyList<OcrReviewedLine>? lines, ValidationContext<T> context)
    {
        if (lines is null || lines.Count == 0)
        {
            context.AddFailure("lines", lines is null ? "The lines field is required." : "The lines field must have at least 1 items.");
            return;
        }

        if (lines.Count > MaxLines)
        {
            context.AddFailure("lines", "The lines field must not have more than 500 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
            if (string.IsNullOrWhiteSpace(line.Description))
            {
                context.AddFailure(prefix + "description", "The description field is required.");
            }
            else if (line.Description.Length > 500)
            {
                context.AddFailure(prefix + "description", "The description field must not be greater than 500 characters.");
            }

            if (line.VatRate is < 0 or > 100)
            {
                context.AddFailure(prefix + "vat_rate", "The vat rate field must be between 0 and 100.");
            }

            if (line.SourceLineIndex is < 0)
            {
                context.AddFailure(prefix + "source_line_index", "The source line index field must be at least 0.");
            }

            CheckIds(line.GlAccountId, prefix + "gl_account_id", context);
            CheckIds(line.VatCodeId, prefix + "vat_code_id", context);
            CheckIds(line.CostCenterId, prefix + "cost_center_id", context);
            CheckIds(line.PurchaseOrderLineId, prefix + "purchase_order_line_id", context);
            CheckIds(line.RfqLineId, prefix + "rfq_line_id", context);
        }
    }

    private static void CheckIdList<T>(IReadOnlyList<Guid?>? ids, string field, ValidationContext<T> context)
    {
        if (ids?.Any(id => id is null || id == Guid.Empty) == true)
        {
            context.AddFailure(field, "The " + field.Replace('_', ' ') + " field must contain valid UUIDs.");
        }
    }

    private static void CheckIds<T>(Guid? id, string field, ValidationContext<T> context)
    {
        if (id == Guid.Empty)
        {
            context.AddFailure(field, "The " + field.Replace('_', ' ') + " field must be a valid UUID.");
        }
    }
}
