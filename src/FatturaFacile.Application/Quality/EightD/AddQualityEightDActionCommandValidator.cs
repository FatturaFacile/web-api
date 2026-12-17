// <copyright file="AddQualityEightDActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="AddQualityEightDActionCommand"/>.</summary>
public sealed class AddQualityEightDActionCommandValidator : AbstractValidator<AddQualityEightDActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddQualityEightDActionCommandValidator"/> class.</summary>
    public AddQualityEightDActionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "kind", command.Kind, Presence.Required, QualityEightDVocabulary.Kinds);
            ContractRules.Text(failures, "description", command.Description, Presence.Required, 1000);
        });
    }
}
