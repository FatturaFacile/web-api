// <copyright file="CreateComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="CreateComplaintCommand"/>.</summary>
public sealed class CreateComplaintCommandValidator : AbstractValidator<CreateComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateComplaintCommandValidator"/> class.</summary>
    /// <param name="rules">The complaint rules.</param>
    public CreateComplaintCommandValidator(ComplaintRules rules)
    {
        this.Check((command, failures) => ComplaintRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
