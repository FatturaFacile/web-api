// <copyright file="ArtifactCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>One check of a stored document.</summary>
/// <param name="Id">The check.</param>
/// <param name="Passed">Whether it passed.</param>
/// <param name="Detail">What was compared.</param>
public sealed record ArtifactCheckDto(string Id, bool Passed, string? Detail);
