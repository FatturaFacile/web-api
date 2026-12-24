// <copyright file="ReconcileTaxF24CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ReconcileTaxF24Command"/>.</summary>
public sealed class ReconcileTaxF24CommandValidator : AbstractValidator<ReconcileTaxF24Command>
{
    /// <summary>The largest accepted receipt, in bytes.</summary>
    public const int MaxReceiptBytes = 10 * 1024 * 1024;

    private static readonly string[] Extensions = [".pdf", ".txt", ".xml"];

    /// <summary>Initializes a new instance of the <see cref="ReconcileTaxF24CommandValidator"/> class.</summary>
    public ReconcileTaxF24CommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ReconcileTaxF24Command command, ValidationContext<ReconcileTaxF24Command> context)
    {
        TaxPaymentChecks.Text(context, "protocol_number", command.ProtocolNumber, 40);
        if (command.Receipt is not { } receipt)
        {
            return;
        }

        if (receipt.Content.Length > MaxReceiptBytes)
        {
            context.AddFailure("receipt", "The receipt field must not be greater than 10240 kilobytes.");
        }

        if (!Extensions.Contains(Path.GetExtension(receipt.FileName), StringComparer.OrdinalIgnoreCase))
        {
            context.AddFailure("receipt", "The receipt field must be a file of type: pdf, txt, xml.");
        }
    }
}
