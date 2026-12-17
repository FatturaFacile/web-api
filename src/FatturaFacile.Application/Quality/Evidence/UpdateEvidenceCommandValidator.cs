// <copyright file="UpdateEvidenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Validates <see cref="UpdateEvidenceCommand"/>.</summary>
public sealed class UpdateEvidenceCommandValidator : AbstractValidator<UpdateEvidenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateEvidenceCommandValidator"/> class.</summary>
    public UpdateEvidenceCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "caption", command.Caption, Presence.Optional, EvidenceRules.MaxCaption));
    }
}
