// <copyright file="LinkEbillCustomerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Validates <see cref="LinkEbillCustomerCommand"/>.
/// </summary>
public sealed class LinkEbillCustomerCommandValidator : AbstractValidator<LinkEbillCustomerCommand>
{
    private const int ParticipantIdMaxLength = 64;

    /// <summary>
    /// Initializes a new instance of the <see cref="LinkEbillCustomerCommandValidator"/> class.
    /// </summary>
    public LinkEbillCustomerCommandValidator()
    {
        _ = RuleFor(c => c.ParticipantId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The participant id field is required.")
            .MaximumLength(ParticipantIdMaxLength).WithMessage("The participant id field must not be greater than 64 characters.")
            .OverridePropertyName("participant_id");
    }
}
