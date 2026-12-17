// <copyright file="StartInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Validates <see cref="StartInspectionCommand"/>.</summary>
public sealed class StartInspectionCommandValidator : AbstractValidator<StartInspectionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartInspectionCommandValidator"/> class.</summary>
    /// <param name="references">The member lookups.</param>
    public StartInspectionCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "plan_id", command.PlanId, Presence.Required);
            ContractRules.Text(failures, "lot_number", command.LotNumber, Presence.Optional, 80);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, 80);
            ContractRules.OneOf(failures, "reference_type", command.ReferenceType, Presence.Optional, QmcVocabulary.ReferenceTypes);
            ContractRules.Text(failures, "reference_id", command.ReferenceId, Presence.Optional, 64);
            ContractRules.Text(failures, "reference_label", command.ReferenceLabel, Presence.Optional, 200);
            ContractRules.Amount(failures, "quantity_inspected", command.QuantityInspected, Presence.Optional, 0m, 999_999_999m);
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckMemberAsync(failures, "inspector_id", command.InspectorId.Value, cancellationToken));
    }
}
