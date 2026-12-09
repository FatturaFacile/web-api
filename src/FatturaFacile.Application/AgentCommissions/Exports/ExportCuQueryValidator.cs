// <copyright file="ExportCuQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Validates <see cref="ExportCuQuery"/> (the rules of the Laravel "ExportRequest").
/// </summary>
public sealed class ExportCuQueryValidator : AbstractValidator<ExportCuQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportCuQueryValidator"/> class.
    /// </summary>
    public ExportCuQueryValidator()
    {
        _ = RuleFor(q => q.Year).Custom((value, context) => YearRules.Check(value, "year", required: true, context));
    }
}
