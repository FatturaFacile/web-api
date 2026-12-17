// <copyright file="UpdateRcaAnalysisCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Validates <see cref="UpdateRcaAnalysisCommand"/> against the method of the stored analysis.</summary>
public sealed class UpdateRcaAnalysisCommandValidator : AbstractValidator<UpdateRcaAnalysisCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRcaAnalysisCommandValidator"/> class.</summary>
    /// <param name="analyses">The analyses.</param>
    public UpdateRcaAnalysisCommandValidator(IRepository<QualityRootCauseAnalysis> analyses)
    {
        this.Check((command, failures) => RcaAnalysisRules.Check(failures, command, creating: false));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Content.Value is null)
            {
                return;
            }

            var analysis = await analyses.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false);
            if (analysis is not null)
            {
                RcaContentValidation.Check(failures, analysis.Method, command.Content.Value);
            }
        });
    }
}
