// <copyright file="DeclineRfqInvitationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="DeclineRfqInvitationCommand"/> (Laravel "DeclineRfqInvitationRequest").
/// </summary>
public sealed class DeclineRfqInvitationCommandValidator : AbstractValidator<DeclineRfqInvitationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeclineRfqInvitationCommandValidator"/> class.
    /// </summary>
    public DeclineRfqInvitationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => RfqRules.MaxLength(context, "reason", command.Reason, CancelRfqCommandValidator.ReasonMaxLength));
    }
}
