// <copyright file="ReverseInventoryLandedCostCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Validates <see cref="ReverseInventoryLandedCostCommand"/>.
/// </summary>
public sealed class ReverseInventoryLandedCostCommandValidator : AbstractValidator<ReverseInventoryLandedCostCommand>
{
    private const int ReasonMinLength = 3;
    private const int ReasonMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseInventoryLandedCostCommandValidator"/> class.
    /// </summary>
    public ReverseInventoryLandedCostCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, ReasonMaxLength);
            if (command.Reason.Value is { Length: > 0 and < ReasonMinLength })
            {
                ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
            }
        });
    }
}
