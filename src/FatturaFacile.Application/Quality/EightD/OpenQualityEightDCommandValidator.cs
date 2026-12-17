// <copyright file="OpenQualityEightDCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="OpenQualityEightDCommand"/>.</summary>
public sealed class OpenQualityEightDCommandValidator : AbstractValidator<OpenQualityEightDCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenQualityEightDCommandValidator"/> class.</summary>
    /// <param name="rules">The content rules.</param>
    public OpenQualityEightDCommandValidator(QualityEightDContentRules rules)
    {
        this.Check((command, failures) =>
        {
            QualityEightDContentRules.Check(failures, command, Presence.Required);
            if (command.NcrIds.Value is not { Count: > 0 and <= 50 })
            {
                ContractRules.Add(failures, "ncr_ids", "The ncr ids field must have between 1 and 50 items.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMembersAsync(failures, command, cancellationToken));
    }
}
