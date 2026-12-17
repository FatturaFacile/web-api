// <copyright file="CloseNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates a closure.</summary>
public sealed class CloseNonconformityCommandValidator : AbstractValidator<CloseNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseNonconformityCommandValidator"/> class.</summary>
    public CloseNonconformityCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "closure_notes", command.ClosureNotes, Presence.Optional, 4000));
    }
}
