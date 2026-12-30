// <copyright file="GenerateInlNotificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="GenerateInlNotificationCommand"/>.</summary>
public sealed class GenerateInlNotificationCommandValidator : AbstractValidator<GenerateInlNotificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateInlNotificationCommandValidator"/> class.</summary>
    public GenerateInlNotificationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(GenerateInlNotificationCommand command, ValidationContext<GenerateInlNotificationCommand> context)
    {
        RecipientChecks.Required(context, "work_start_date", command.WorkStartDate is null);
        RecipientChecks.Required(context, "work_end_date", command.WorkEndDate is null);
        if (command.WorkEndDate < command.WorkStartDate)
        {
            context.AddFailure("work_end_date", "The work end date field must be a date after or equal to work start date.");
        }

        RecipientChecks.Required(context, "activity_description", string.IsNullOrWhiteSpace(command.ActivityDescription));
        TaxPaymentChecks.Text(context, "activity_description", command.ActivityDescription, 2000);
        TaxPaymentChecks.Text(context, "work_place", command.WorkPlace, 200);
        RecipientChecks.Amount(context, "estimated_compensation", command.EstimatedCompensation);
    }
}
