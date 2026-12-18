// <copyright file="ExportSecoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ExportSecoQuery"/>.</summary>
public sealed class ExportSecoQueryValidator : AbstractValidator<ExportSecoQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportSecoQueryValidator"/> class.</summary>
    public ExportSecoQueryValidator()
    {
        this.Check<ExportSecoQuery>((query, failures) => AttExportRules.CheckPeriod(failures, query.From, query.To, query.Format));
    }
}
