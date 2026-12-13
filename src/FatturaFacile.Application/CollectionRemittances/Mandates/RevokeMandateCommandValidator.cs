// <copyright file="RevokeMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Validates <see cref="RevokeMandateCommand"/>.</summary>
public sealed class RevokeMandateCommandValidator : AbstractValidator<RevokeMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RevokeMandateCommandValidator"/> class.</summary>
    public RevokeMandateCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 255));
    }
}
