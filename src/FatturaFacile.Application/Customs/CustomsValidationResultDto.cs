// <copyright file="CustomsValidationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>The outcome of the checks of a declaration.</summary>
/// <param name="Errors">The errors; without any the declaration is validated.</param>
/// <param name="Warnings">What could not be checked.</param>
/// <param name="Status">The status of the declaration afterwards.</param>
public sealed record CustomsValidationResultDto(IReadOnlyList<CustomsValidationIssue> Errors, IReadOnlyList<string> Warnings, string Status);
