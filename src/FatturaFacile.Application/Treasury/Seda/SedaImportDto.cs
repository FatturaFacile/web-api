// <copyright file="SedaImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The outcome of an imported acceptance report.</summary>
/// <param name="Accepted">The accepted requests.</param>
/// <param name="Rejected">The refused requests.</param>
/// <param name="Unmatched">The references that match no request.</param>
public sealed record SedaImportDto(int Accepted, int Rejected, IReadOnlyList<string> Unmatched);
