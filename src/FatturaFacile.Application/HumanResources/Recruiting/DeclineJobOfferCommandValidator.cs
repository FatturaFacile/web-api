// <copyright file="DeclineJobOfferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="DeclineJobOfferCommand"/>.</summary>
public sealed class DeclineJobOfferCommandValidator : AbstractValidator<DeclineJobOfferCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DeclineJobOfferCommandValidator"/> class.</summary>
    public DeclineJobOfferCommandValidator()
    {
        this.Check<DeclineJobOfferCommand>((command, failures) => ContractRules.Text(failures, "note", command.Note, Presence.Optional, 2000));
    }
}
