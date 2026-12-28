// <copyright file="DssSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The document a record comes from.</summary>
/// <param name="Type">The kind of document.</param>
/// <param name="Id">The document.</param>
public sealed record DssSourceDto(string Type, Guid Id);
