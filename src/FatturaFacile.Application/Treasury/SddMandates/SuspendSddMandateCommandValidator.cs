// <copyright file="SuspendSddMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Validates <see cref="SuspendSddMandateCommand"/>.</summary>
public sealed class SuspendSddMandateCommandValidator : AbstractValidator<SuspendSddMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SuspendSddMandateCommandValidator"/> class.</summary>
    public SuspendSddMandateCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 255));
    }
}
