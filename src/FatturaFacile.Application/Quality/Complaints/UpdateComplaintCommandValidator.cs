// <copyright file="UpdateComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="UpdateComplaintCommand"/>.</summary>
public sealed class UpdateComplaintCommandValidator : AbstractValidator<UpdateComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateComplaintCommandValidator"/> class.</summary>
    /// <param name="rules">The complaint rules.</param>
    public UpdateComplaintCommandValidator(ComplaintRules rules)
    {
        this.Check((command, failures) => ComplaintRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
