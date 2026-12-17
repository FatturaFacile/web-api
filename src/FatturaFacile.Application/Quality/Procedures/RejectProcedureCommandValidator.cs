// <copyright file="RejectProcedureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Validates <see cref="RejectProcedureCommand"/>.</summary>
public sealed class RejectProcedureCommandValidator : AbstractValidator<RejectProcedureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectProcedureCommandValidator"/> class.</summary>
    public RejectProcedureCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 2000));
    }
}
