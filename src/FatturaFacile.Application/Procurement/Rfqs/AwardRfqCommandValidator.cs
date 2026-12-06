// <copyright file="AwardRfqCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="AwardRfqCommand"/> (Laravel "AwardRfqRequest").
/// </summary>
public sealed class AwardRfqCommandValidator : AbstractValidator<AwardRfqCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AwardRfqCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public AwardRfqCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Mode(command, context);
            LineAwards(command, context);
            if (command.ExpectedDeliveryDate is { } day && day < DateOnly.FromDateTime(clock.UtcNow))
            {
                context.AddFailure("expected_delivery_date", "The expected delivery date field must be a date after or equal to today.");
            }

            RfqRules.MaxLength(context, "notes", command.Notes, RfqRules.NotesMaxLength);
        });
    }

    private static void Mode(AwardRfqCommand command, ValidationContext<AwardRfqCommand> context)
    {
        if (command.AwardMode is not null
            && !string.Equals(command.AwardMode, AwardRfqCommand.FullMode, StringComparison.Ordinal)
            && !command.IsSplit)
        {
            context.AddFailure("award_mode", "The selected award mode is invalid.");
        }
    }

    private static void LineAwards(AwardRfqCommand command, ValidationContext<AwardRfqCommand> context)
    {
        if (command.LineAwards.Count == 0)
        {
            if (command.IsSplit)
            {
                context.AddFailure("line_awards", "The line awards field is required when award mode is split.");
            }

            return;
        }

        for (var index = 0; index < command.LineAwards.Count; index++)
        {
            var key = "line_awards." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (command.LineAwards[index].RfqLineId == Guid.Empty)
            {
                context.AddFailure(key + "rfq_line_id", "The line awards " + index.ToString(CultureInfo.InvariantCulture) + " rfq line id field must be a valid UUID.");
            }

            if (command.LineAwards[index].SupplierBidLineId == Guid.Empty)
            {
                context.AddFailure(key + "supplier_bid_line_id", "The line awards " + index.ToString(CultureInfo.InvariantCulture) + " supplier bid line id field must be a valid UUID.");
            }
        }
    }
}
