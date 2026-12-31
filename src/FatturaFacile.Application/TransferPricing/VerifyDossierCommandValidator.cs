// <copyright file="VerifyDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="VerifyDossierCommand"/>.</summary>
public sealed class VerifyDossierCommandValidator : AbstractValidator<VerifyDossierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyDossierCommandValidator"/> class.</summary>
    public VerifyDossierCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TransferPricingChecks.MaxLength(context, "note", command.Note, 2000));
    }
}
