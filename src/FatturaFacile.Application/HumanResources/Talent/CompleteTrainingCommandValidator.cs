// <copyright file="CompleteTrainingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Validates <see cref="CompleteTrainingCommand"/>.</summary>
public sealed class CompleteTrainingCommandValidator : AbstractValidator<CompleteTrainingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteTrainingCommandValidator"/> class.</summary>
    public CompleteTrainingCommandValidator()
    {
        this.Check<CompleteTrainingCommand>((command, failures) =>
            ContractRules.Amount(failures, "score", command.Score, Presence.Optional, 0m, TrainingRules.DefaultScore));
    }
}
