// <copyright file="VoidSignatureEnvelopeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="VoidSignatureEnvelopeCommand"/>.</summary>
public sealed class VoidSignatureEnvelopeCommandValidator : AbstractValidator<VoidSignatureEnvelopeCommand>
{
    private const int MaxReason = 500;

    /// <summary>Initializes a new instance of the <see cref="VoidSignatureEnvelopeCommandValidator"/> class.</summary>
    public VoidSignatureEnvelopeCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .MaximumLength(MaxReason)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
    }
}
