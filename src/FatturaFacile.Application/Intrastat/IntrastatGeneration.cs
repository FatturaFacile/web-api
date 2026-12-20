// <copyright file="IntrastatGeneration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The lines of a declaration that is generated, and the report of the generation.</summary>
/// <param name="Lines">The lines, not stored yet.</param>
/// <param name="Report">The report.</param>
public sealed record IntrastatGeneration(IReadOnlyList<IntrastatDeclarationLine> Lines, IntrastatGenerationReport Report);
