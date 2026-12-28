// <copyright file="ExportWorkingHoursQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Validates <see cref="ExportWorkingHoursQuery"/>.</summary>
public sealed class ExportWorkingHoursQueryValidator : WorkingHoursInputValidator<ExportWorkingHoursQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportWorkingHoursQueryValidator"/> class.</summary>
    public ExportWorkingHoursQueryValidator()
        : base(q => q.Input)
    {
    }
}
