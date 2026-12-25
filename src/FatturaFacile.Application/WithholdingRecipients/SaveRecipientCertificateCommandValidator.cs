// <copyright file="SaveRecipientCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="SaveRecipientCertificateCommand"/>.</summary>
public sealed class SaveRecipientCertificateCommandValidator : AbstractValidator<SaveRecipientCertificateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRecipientCertificateCommandValidator"/> class.</summary>
    public SaveRecipientCertificateCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveRecipientCertificateCommand command, ValidationContext<SaveRecipientCertificateCommand> context)
    {
        RecipientChecks.Required(context, "fiscal_year", command.FiscalYear is null);
        RecipientChecks.Required(context, "received_on", command.ReceivedOn is null);
        RecipientChecks.Required(context, "valid_from", command.ValidFrom is null);
        RecipientChecks.Required(context, "valid_to", command.ValidTo is null);
        RecipientChecks.Year(context, "fiscal_year", command.FiscalYear);
        if (command.ValidTo < command.ValidFrom)
        {
            context.AddFailure("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        TaxPaymentChecks.Text(context, "pec_message_id", command.PecMessageId, 200);
        TaxPaymentChecks.Text(context, "pec_archive_reference", command.PecArchiveReference, 200);
        TaxPaymentChecks.Text(context, "notes", command.Notes, 2000);
    }
}
