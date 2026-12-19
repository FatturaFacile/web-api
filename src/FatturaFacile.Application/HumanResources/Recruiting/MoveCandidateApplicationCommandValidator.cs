// <copyright file="MoveCandidateApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="MoveCandidateApplicationCommand"/>.</summary>
public sealed class MoveCandidateApplicationCommandValidator : AbstractValidator<MoveCandidateApplicationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MoveCandidateApplicationCommandValidator"/> class.</summary>
    public MoveCandidateApplicationCommandValidator()
    {
        this.Check<MoveCandidateApplicationCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "stage", command.Stage, Presence.Required, ApplicationStages.All);
            ContractRules.WholeNumber(failures, "board_position", command.BoardPosition, Presence.Optional, 0);
            var rejecting = string.Equals(command.Stage.Or(fallback: null), ApplicationStages.Rejected, StringComparison.Ordinal);
            ContractRules.OneOf(failures, "rejection_reason_code", command.RejectionReasonCode, rejecting ? Presence.Required : Presence.Optional, RejectionReasonCodes.All);
            ContractRules.Text(failures, "rejection_note", command.RejectionNote, Presence.Optional, 2000);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 2000);
        });
    }
}
