// <copyright file="LinkComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="LinkComplaintCommand"/>.</summary>
public sealed class LinkComplaintCommandValidator : AbstractValidator<LinkComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkComplaintCommandValidator"/> class.</summary>
    /// <param name="rules">The complaint rules.</param>
    public LinkComplaintCommandValidator(ComplaintRules rules)
    {
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckLinkAsync(failures, command.NonconformityId.Value, command.CapaActionId.Value, cancellationToken));
    }
}
