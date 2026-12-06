// <copyright file="RecordLegacyQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="RecordLegacyQuoteCommand"/> (Laravel "StoreSupplierQuoteRequest").
/// </summary>
public sealed class RecordLegacyQuoteCommandValidator : AbstractValidator<RecordLegacyQuoteCommand>
{
    private const int MaxLeadTimeDays = 3650;
    private const int ReferenceMaxLength = 100;
    private const int MaxTaxRate = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordLegacyQuoteCommandValidator"/> class.
    /// </summary>
    public RecordLegacyQuoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Header(command, context);
            if (command.Lines.Count == 0)
            {
                context.AddFailure("lines", "The lines field must have at least 1 items.");
                return;
            }

            for (var index = 0; index < command.Lines.Count; index++)
            {
                Line(command, context, index);
            }
        });
    }

    private static string Key(int index, string field) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void Header(RecordLegacyQuoteCommand command, ValidationContext<RecordLegacyQuoteCommand> context)
    {
        if (command.SupplierId is null)
        {
            context.AddFailure("supplier_id", "The supplier id field is required.");
        }
        else if (command.SupplierId == Guid.Empty)
        {
            context.AddFailure("supplier_id", "The supplier id field must be a valid UUID.");
        }

        if (command.QuoteDate is null)
        {
            context.AddFailure("quote_date", "The quote date field is required.");
        }

        if (command.ValidUntil is { } until && command.QuoteDate is { } quoted && until < quoted)
        {
            context.AddFailure("valid_until", "The valid until field must be a date after or equal to quote date.");
        }

        if (command.LeadTimeDays is < 0 or > MaxLeadTimeDays)
        {
            context.AddFailure("lead_time_days", $"The lead time days field must be between 0 and {MaxLeadTimeDays.ToString(CultureInfo.InvariantCulture)}.");
        }

        RfqRules.MaxLength(context, "quote_reference", command.QuoteReference, ReferenceMaxLength);
        RfqRules.MaxLength(context, "notes", command.Notes, RfqRules.NotesMaxLength);
    }

    private static void Line(RecordLegacyQuoteCommand command, ValidationContext<RecordLegacyQuoteCommand> context, int index)
    {
        var line = command.Lines[index];
        if (line.RfqLineId == Guid.Empty)
        {
            context.AddFailure(Key(index, "rfq_line_id"), "The rfq line id field must be a valid UUID.");
        }
        else if (command.Lines.Take(index).Any(other => other.RfqLineId == line.RfqLineId))
        {
            context.AddFailure(Key(index, "rfq_line_id"), "The rfq line id field has a duplicate value.");
        }

        if (line.UnitPrice is null)
        {
            context.AddFailure(Key(index, "unit_price"), "The unit price field is required.");
        }
        else if (line.UnitPrice < 0m || !ProcurementInputs.HasAtMostDecimals(line.UnitPrice.Value, 4))
        {
            context.AddFailure(Key(index, "unit_price"), "The unit price field must be a number of at least 0 with up to 4 decimal places.");
        }

        if (line.Quantity is { } quantity && (quantity <= 0m || !ProcurementInputs.HasAtMostDecimals(quantity, 4)))
        {
            context.AddFailure(Key(index, "quantity"), "The quantity field must be greater than 0 with up to 4 decimal places.");
        }

        if (line.TaxRate is { } rate && (rate < 0m || rate > MaxTaxRate || !ProcurementInputs.HasAtMostTwoDecimals(rate)))
        {
            context.AddFailure(Key(index, "tax_rate"), "The tax rate field must be between 0 and 100 with up to 2 decimal places.");
        }

        if (line.LeadTimeDays is < 0 or > MaxLeadTimeDays)
        {
            context.AddFailure(Key(index, "lead_time_days"), $"The lead time days field must be between 0 and {MaxLeadTimeDays.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
