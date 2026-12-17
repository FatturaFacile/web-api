// <copyright file="RejectComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="RejectComplaintCommand"/>.</summary>
public sealed class RejectComplaintCommandValidator : AbstractValidator<RejectComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectComplaintCommandValidator"/> class.</summary>
    public RejectComplaintCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 2000));
    }
}
