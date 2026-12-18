// <copyright file="PunchImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>The outcome of an import of punches.</summary>
/// <param name="Accepted">The punches that were recorded.</param>
/// <param name="Duplicates">The punches that were already imported.</param>
/// <param name="Rejected">The punches that were refused, with the reason.</param>
public sealed record PunchImportResultDto(int Accepted, int Duplicates, IReadOnlyList<PunchRejectionDto> Rejected);
