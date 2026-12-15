// <copyright file="UpdatePickingWaveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="UpdatePickingWaveCommand"/>.</summary>
public sealed class UpdatePickingWaveCommandValidator : AbstractValidator<UpdatePickingWaveCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePickingWaveCommandValidator"/> class.</summary>
    public UpdatePickingWaveCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, PickingWave.NotesMaxLength));
    }
}
