// <copyright file="ExportCamtCsvQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Validates <see cref="ExportCamtCsvQuery"/>.</summary>
public sealed class ExportCamtCsvQueryValidator : CamtFilesValidator<ExportCamtCsvQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportCamtCsvQueryValidator"/> class.</summary>
    public ExportCamtCsvQueryValidator()
        : base(q => q.Files)
    {
        _ = RuleFor(q => q.Rows).Must(rows => rows is null || rows.Count <= CamtLimits.MaxMovements)
            .WithMessage("Too many rows.").OverridePropertyName("rows");
    }
}
