// <copyright file="RunGrIrClosingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The outcome of running the closing of a period.
/// </summary>
/// <param name="Run">The closing with its lines.</param>
/// <param name="Created">Whether the closing was created now (otherwise the period was already closed).</param>
public sealed record RunGrIrClosingResult(GrIrClosingRunDto Run, bool Created);
