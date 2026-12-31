// <copyright file="GovSeedObligationTemplatesResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The outcome of a seeding.</summary>
/// <param name="Created">The obligations created.</param>
/// <param name="Skipped">The templates the company already had.</param>
public sealed record GovSeedObligationTemplatesResultDto(int Created, int Skipped);
