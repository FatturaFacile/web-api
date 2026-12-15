// <copyright file="CreatePickingWaveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="CreatePickingWaveCommand"/>.</summary>
public sealed class CreatePickingWaveCommandValidator : AbstractValidator<CreatePickingWaveCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePickingWaveCommandValidator"/> class.</summary>
    /// <param name="rules">The filter checks.</param>
    public CreatePickingWaveCommandValidator(PickingWaveFilterRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check((command, failures) =>
        {
            if (command.Notes is { Length: > PickingWave.NotesMaxLength })
            {
                ContractRules.Add(failures, "notes", $"The notes field must not be greater than {PickingWave.NotesMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckAsync(failures, command.Filters, cancellationToken));
    }
}
