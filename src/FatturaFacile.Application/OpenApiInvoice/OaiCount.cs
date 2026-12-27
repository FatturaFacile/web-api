// <copyright file="OaiCount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A number of rows per value.</summary>
/// <param name="Key">The value.</param>
/// <param name="Total">The number of rows.</param>
public sealed record OaiCount(string Key, int Total);
