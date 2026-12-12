// <copyright file="DamageLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates a damage report.
/// </summary>
public sealed class DamageLoadUnitCommandValidator : AbstractValidator<DamageLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DamageLoadUnitCommandValidator"/> class.
    /// </summary>
    public DamageLoadUnitCommandValidator()
    {
            this.Check((command, failures) => ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, LoadUnit.NotesMaxLength));
    }
}
