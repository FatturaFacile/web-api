// <copyright file="CodeOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A coded value of a picker.</summary>
public sealed record CodeOptionDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the value is a mileage category.</summary>
    public bool IsMileage { get; init; }
}
