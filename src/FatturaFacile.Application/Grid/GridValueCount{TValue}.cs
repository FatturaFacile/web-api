// <copyright file="GridValueCount{TValue}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// A typed distinct value of a column with its row count, as projected by the database.
/// </summary>
/// <typeparam name="TValue">The column type.</typeparam>
/// <param name="Value">The value.</param>
/// <param name="Count">The number of rows.</param>
public sealed record GridValueCount<TValue>(TValue Value, int Count);
