// <copyright file="ExportedFeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>A fee of the exported person.</summary>
/// <param name="Description">The description.</param>
/// <param name="NetAmount">The amount due.</param>
/// <param name="StartsOn">The start.</param>
/// <param name="EndsOn">The end.</param>
public sealed record ExportedFeeDto(string Description, decimal NetAmount, DateOnly StartsOn, DateOnly? EndsOn);
