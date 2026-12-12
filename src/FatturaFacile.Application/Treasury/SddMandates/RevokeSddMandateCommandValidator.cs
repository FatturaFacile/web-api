// <copyright file="RevokeSddMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Validates <see cref="RevokeSddMandateCommand"/>.</summary>
public sealed class RevokeSddMandateCommandValidator : AbstractValidator<RevokeSddMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RevokeSddMandateCommandValidator"/> class.</summary>
    public RevokeSddMandateCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 255));
    }
}
