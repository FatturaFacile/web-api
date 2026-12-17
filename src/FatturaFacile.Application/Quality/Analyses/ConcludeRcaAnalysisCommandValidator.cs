// <copyright file="ConcludeRcaAnalysisCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Validates <see cref="ConcludeRcaAnalysisCommand"/>.</summary>
public sealed class ConcludeRcaAnalysisCommandValidator : AbstractValidator<ConcludeRcaAnalysisCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConcludeRcaAnalysisCommandValidator"/> class.</summary>
    public ConcludeRcaAnalysisCommandValidator()
    {
            this.Check((command, failures) => ContractRules.Text(failures, "root_cause", command.RootCause, Presence.Optional, 4000));
    }
}
