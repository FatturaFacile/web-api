// <copyright file="LookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The lookups of the plan wizard.
/// </summary>
/// <param name="Presets">The preset templates with their installments, by name.</param>
public sealed record LookupsDto(IReadOnlyDictionary<string, IReadOnlyList<InstallmentInput>> Presets);
