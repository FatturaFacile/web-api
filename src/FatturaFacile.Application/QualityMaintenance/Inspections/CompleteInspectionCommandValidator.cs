// <copyright file="CompleteInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Validates <see cref="CompleteInspectionCommand"/>.</summary>
public sealed class CompleteInspectionCommandValidator : AbstractValidator<CompleteInspectionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteInspectionCommandValidator"/> class.</summary>
    public CompleteInspectionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "override_status", command.OverrideStatus, Presence.Optional, QmcVocabulary.FinalInspectionStatuses);
            ContractRules.Text(failures, "disposition_notes", command.DispositionNotes, Presence.Optional, 5000);
            ContractRules.Amount(failures, "quantity_inspected", command.QuantityInspected, Presence.Optional, 0m, 999_999_999m);
            ContractRules.Amount(failures, "quantity_rejected", command.QuantityRejected, Presence.Optional, 0m, 999_999_999m);
        });
    }
}
