// <copyright file="RenewBlanketAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Validates <see cref="RenewBlanketAgreementCommand"/>: the end of the renewal cannot be before its start.
/// </summary>
public sealed class RenewBlanketAgreementCommandValidator : AbstractValidator<RenewBlanketAgreementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RenewBlanketAgreementCommandValidator"/> class.
    /// </summary>
    public RenewBlanketAgreementCommandValidator()
    {
        _ = RuleFor(c => c.ValidTo.Value)
            .Must((command, validTo) => command.ValidFrom.Value is not { } validFrom || validTo >= validFrom)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .When(c => c.ValidTo.Value is not null)
            .OverridePropertyName("valid_to");
    }
}
