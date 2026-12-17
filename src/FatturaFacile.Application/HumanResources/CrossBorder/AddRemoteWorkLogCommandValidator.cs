// <copyright file="AddRemoteWorkLogCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Validates <see cref="AddRemoteWorkLogCommand"/>.</summary>
public sealed class AddRemoteWorkLogCommandValidator : AbstractValidator<AddRemoteWorkLogCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddRemoteWorkLogCommandValidator"/> class.</summary>
    public AddRemoteWorkLogCommandValidator()
    {
        this.Check<AddRemoteWorkLogCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "day_fraction", command.DayFraction, Presence.Optional, 0.1m, 1m);
            ContractRules.Text(failures, "source", command.Source, Presence.Optional, 32);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 500);
        });
    }
}
