// <copyright file="CancelNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates a cancellation.</summary>
public sealed class CancelNonconformityCommandValidator : AbstractValidator<CancelNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelNonconformityCommandValidator"/> class.</summary>
    public CancelNonconformityCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 2000));
    }
}
