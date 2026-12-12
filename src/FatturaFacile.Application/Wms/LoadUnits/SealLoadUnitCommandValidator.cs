// <copyright file="SealLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates a seal.
/// </summary>
public sealed class SealLoadUnitCommandValidator : AbstractValidator<SealLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SealLoadUnitCommandValidator"/> class.
    /// </summary>
    public SealLoadUnitCommandValidator()
    {
            this.Check((command, failures) => ContractRules.Text(failures, "seal_number", command.SealNumber, Presence.Optional, LoadUnit.SealNumberMaxLength));
    }
}
