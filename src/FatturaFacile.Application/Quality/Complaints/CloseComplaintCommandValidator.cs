// <copyright file="CloseComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="CloseComplaintCommand"/>.</summary>
public sealed class CloseComplaintCommandValidator : AbstractValidator<CloseComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseComplaintCommandValidator"/> class.</summary>
    public CloseComplaintCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "closure_notes", command.ClosureNotes, Presence.Optional, 4000));
    }
}
