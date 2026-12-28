// <copyright file="GovSodSeedResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The outcome of adopting the standard rules.</summary>
/// <param name="Created">The rules added.</param>
/// <param name="Skipped">The rules the company already had.</param>
public sealed record GovSodSeedResultDto(int Created, int Skipped);
