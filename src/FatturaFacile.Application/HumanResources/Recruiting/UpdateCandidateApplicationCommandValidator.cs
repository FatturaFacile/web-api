// <copyright file="UpdateCandidateApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="UpdateCandidateApplicationCommand"/>.</summary>
public sealed class UpdateCandidateApplicationCommandValidator : AbstractValidator<UpdateCandidateApplicationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCandidateApplicationCommandValidator"/> class.</summary>
    public UpdateCandidateApplicationCommandValidator()
    {
        this.Check<UpdateCandidateApplicationCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 20_000);
            ContractRules.Text(failures, "phone", command.Phone, Presence.Optional, 50);
        });
    }
}
