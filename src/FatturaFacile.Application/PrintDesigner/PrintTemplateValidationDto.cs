// <copyright file="PrintTemplateValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The outcome of the validation of a draft template.</summary>
public sealed class PrintTemplateValidationDto
{
    /// <summary>Gets a value indicating whether the draft breaks no blocking rule.</summary>
    public bool Valid { get; init; }

    /// <summary>Gets the blocking violations.</summary>
    public IReadOnlyList<PrintViolationDto> Violations { get; init; } = [];

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<PrintViolationDto> Warnings { get; init; } = [];

    /// <summary>Gets the compliance badges.</summary>
    public PrintComplianceBadges Compliance { get; init; } = new(SixCertified: false, FatturaPaCompliant: false);
}
