// <copyright file="CreateRcaAnalysisCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Validates <see cref="CreateRcaAnalysisCommand"/>.</summary>
public sealed class CreateRcaAnalysisCommandValidator : AbstractValidator<CreateRcaAnalysisCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRcaAnalysisCommandValidator"/> class.</summary>
    public CreateRcaAnalysisCommandValidator()
    {
            this.Check((command, failures) =>
            {
                ContractRules.OneOf(failures, "method", command.Method, Presence.Required, QualityVocabulary.RcaMethods);
                RcaAnalysisRules.Check(failures, command, creating: true);
                RcaContentValidation.Check(failures, command.Method.Value ?? string.Empty, command.Content.Value);
            });
    }
}
