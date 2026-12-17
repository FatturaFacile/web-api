// <copyright file="CreateProcedureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Validates <see cref="CreateProcedureCommand"/>.</summary>
public sealed class CreateProcedureCommandValidator : AbstractValidator<CreateProcedureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateProcedureCommandValidator"/> class.</summary>
    /// <param name="references">The references of the quality records.</param>
    public CreateProcedureCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 40);
            ProcedureRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => ProcedureRules.CheckOwnerAsync(failures, references, command, cancellationToken));
    }
}
