// <copyright file="ConcedeInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Validates <see cref="ConcedeInspectionCommand"/>.</summary>
public sealed class ConcedeInspectionCommandValidator : AbstractValidator<ConcedeInspectionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConcedeInspectionCommandValidator"/> class.</summary>
    public ConcedeInspectionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "concession_notes", command.ConcessionNotes, Presence.Required, 2000));
    }
}
