// <copyright file="CloneRoutingRevisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Validates the new revision label.</summary>
public sealed class CloneRoutingRevisionCommandValidator : AbstractValidator<CloneRoutingRevisionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloneRoutingRevisionCommandValidator"/> class.</summary>
    public CloneRoutingRevisionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Revision?.Length > 20)
            {
                ContractRules.Add(failures, "revision", "The revision field must not be greater than 20 characters.");
            }
        });
    }
}
