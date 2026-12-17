// <copyright file="TriggerInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Validates <see cref="TriggerInspectionCommand"/>.</summary>
public sealed class TriggerInspectionCommandValidator : AbstractValidator<TriggerInspectionCommand>
{
    private const decimal MaxQuantity = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="TriggerInspectionCommandValidator"/> class.</summary>
    public TriggerInspectionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "trigger_stage", command.TriggerStage, Presence.Required, QualityInspectionVocabulary.TriggerStages);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MaxQuantity, minExclusive: true);
            ContractRules.Text(failures, "source_type", command.SourceType, Presence.Optional, 60);
            ContractRules.Text(failures, "source_reference", command.SourceReference, Presence.Optional, 120);
            ContractRules.Text(failures, "lot_code", command.LotCode, Presence.Optional, 80);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, 80);
        });
    }
}
