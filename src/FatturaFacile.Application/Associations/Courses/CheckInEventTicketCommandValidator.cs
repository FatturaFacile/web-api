// <copyright file="CheckInEventTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="CheckInEventTicketCommand"/>.</summary>
public sealed class CheckInEventTicketCommandValidator : AbstractValidator<CheckInEventTicketCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckInEventTicketCommandValidator"/> class.</summary>
    public CheckInEventTicketCommandValidator()
    {
        _ = RuleFor(x => x.TicketCode).NotEmpty().MaximumLength(40).OverridePropertyName("ticket_code");
    }
}
