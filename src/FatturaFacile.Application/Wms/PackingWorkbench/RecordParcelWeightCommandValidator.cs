// <copyright file="RecordParcelWeightCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="RecordParcelWeightCommand"/>.</summary>
public sealed class RecordParcelWeightCommandValidator : AbstractValidator<RecordParcelWeightCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordParcelWeightCommandValidator"/> class.</summary>
    public RecordParcelWeightCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "source", command.Source, Presence.Required, WmsParcelWeightSources.All);
            var needed = string.Equals(command.Source.Value, WmsParcelWeightSources.Theoretical, StringComparison.Ordinal) ? Presence.Optional : Presence.Required;
            ContractRules.Amount(failures, "weight_kg", command.WeightKg, needed, 0m, PackingWorkbenchRules.MaxWeight, minExclusive: true);
        });
    }
}
