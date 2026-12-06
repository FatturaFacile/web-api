// <copyright file="ConsolidationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The document lines of a conversion and the document line each prepared line ended up in.
/// </summary>
/// <param name="DocumentLines">The lines of the document.</param>
/// <param name="DocumentIndexOf">For every prepared line, the index of its document line.</param>
public sealed record ConsolidationResult(IReadOnlyList<PreparedConversionLine> DocumentLines, IReadOnlyList<int> DocumentIndexOf);
