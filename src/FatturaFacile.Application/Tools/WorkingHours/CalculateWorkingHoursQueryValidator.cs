// <copyright file="CalculateWorkingHoursQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Validates <see cref="CalculateWorkingHoursQuery"/>.</summary>
public sealed class CalculateWorkingHoursQueryValidator : WorkingHoursInputValidator<CalculateWorkingHoursQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateWorkingHoursQueryValidator"/> class.</summary>
    public CalculateWorkingHoursQueryValidator()
        : base(q => q.Input)
    {
    }
}
