// <copyright file="UpdateQualityEightDCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="UpdateQualityEightDCommand"/>.</summary>
public sealed class UpdateQualityEightDCommandValidator : AbstractValidator<UpdateQualityEightDCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateQualityEightDCommandValidator"/> class.</summary>
    /// <param name="rules">The content rules.</param>
    public UpdateQualityEightDCommandValidator(QualityEightDContentRules rules)
    {
        this.Check((command, failures) => QualityEightDContentRules.Check(failures, command, Presence.Optional));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMembersAsync(failures, command, cancellationToken));
    }
}
