// <copyright file="UpdateQualityEightDActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="UpdateQualityEightDActionCommand"/>.</summary>
public sealed class UpdateQualityEightDActionCommandValidator : AbstractValidator<UpdateQualityEightDActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateQualityEightDActionCommandValidator"/> class.</summary>
    public UpdateQualityEightDActionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 1000);
            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, QualityEightDVocabulary.ActionStatuses);
            ContractRules.Text(failures, "evidence_notes", command.EvidenceNotes, Presence.Optional, 5000);
        });
    }
}
