// <copyright file="TransmitIntrastatDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="TransmitIntrastatDeclarationCommand"/>.</summary>
public sealed class TransmitIntrastatDeclarationCommandValidator : AbstractValidator<TransmitIntrastatDeclarationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransmitIntrastatDeclarationCommandValidator"/> class.</summary>
    public TransmitIntrastatDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(TransmitIntrastatDeclarationCommand command, ValidationContext<TransmitIntrastatDeclarationCommand> context)
    {
        IntrastatFileRequestChecks.Check(context, command.File, "file_channel");
        IntrastatChecks.OneOf(context, "transmission_channel", command.TransmissionChannel, IntrastatTransmissionChannels.All, required: false, creating: false);
    }
}
