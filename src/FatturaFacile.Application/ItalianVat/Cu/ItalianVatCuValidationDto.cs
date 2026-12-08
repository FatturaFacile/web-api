// <copyright file="ItalianVatCuValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// The outcome of the checks before the export.
/// </summary>
/// <param name="Valid">Whether the file can be produced.</param>
/// <param name="Errors">What stops the export.</param>
public sealed record ItalianVatCuValidationDto(bool Valid, IReadOnlyList<ItalianVatCuIssue> Errors);
