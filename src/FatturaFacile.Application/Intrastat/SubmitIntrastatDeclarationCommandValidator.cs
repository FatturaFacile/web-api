// <copyright file="SubmitIntrastatDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="SubmitIntrastatDeclarationCommand"/>.</summary>
public sealed class SubmitIntrastatDeclarationCommandValidator : AbstractValidator<SubmitIntrastatDeclarationCommand>
{
    private const int ProtocolMax = 30;

    /// <summary>Initializes a new instance of the <see cref="SubmitIntrastatDeclarationCommandValidator"/> class.</summary>
    public SubmitIntrastatDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SubmitIntrastatDeclarationCommand command, ValidationContext<SubmitIntrastatDeclarationCommand> context)
    {
        if (!command.ProtocolNumber.HasValue || string.IsNullOrEmpty(command.ProtocolNumber.Value))
        {
            context.AddFailure("protocol_number", "The protocol number field is required.");
        }
        else
        {
            IntrastatChecks.Text(context, "protocol_number", command.ProtocolNumber, ProtocolMax);
        }
    }
}
