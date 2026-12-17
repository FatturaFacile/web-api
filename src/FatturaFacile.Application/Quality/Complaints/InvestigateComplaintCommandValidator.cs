// <copyright file="InvestigateComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="InvestigateComplaintCommand"/>.</summary>
public sealed class InvestigateComplaintCommandValidator : AbstractValidator<InvestigateComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InvestigateComplaintCommandValidator"/> class.</summary>
    /// <param name="rules">The complaint rules.</param>
    public InvestigateComplaintCommandValidator(ComplaintRules rules)
    {
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckOwnerAsync(failures, command.OwnerId.Value, cancellationToken));
    }
}
