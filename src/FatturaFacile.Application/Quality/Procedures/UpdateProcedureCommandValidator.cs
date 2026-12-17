// <copyright file="UpdateProcedureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Validates <see cref="UpdateProcedureCommand"/>.</summary>
public sealed class UpdateProcedureCommandValidator : AbstractValidator<UpdateProcedureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateProcedureCommandValidator"/> class.</summary>
    /// <param name="references">The references of the quality records.</param>
    public UpdateProcedureCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) => ProcedureRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => ProcedureRules.CheckOwnerAsync(failures, references, command, cancellationToken));
    }
}
