// <copyright file="CloseJobOpeningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CloseJobOpeningCommand"/>.</summary>
public sealed class CloseJobOpeningCommandValidator : AbstractValidator<CloseJobOpeningCommand>
{
    /// <summary>The outcomes a job opening can be closed with.</summary>
    public static readonly string[] Outcomes = ["filled", "cancelled"];

    /// <summary>Initializes a new instance of the <see cref="CloseJobOpeningCommandValidator"/> class.</summary>
    public CloseJobOpeningCommandValidator()
    {
        this.Check<CloseJobOpeningCommand>((command, failures) => ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, Outcomes));
    }
}
