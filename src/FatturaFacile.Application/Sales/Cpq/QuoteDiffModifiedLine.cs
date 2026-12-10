// <copyright file="QuoteDiffModifiedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A line that exists in both revisions with different figures.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="ProductId">The product, when any.</param>
/// <param name="Changes">The changed fields by name ("quantity", "unit_price", "configuration", ...).</param>
public sealed record QuoteDiffModifiedLine(string Description, Guid? ProductId, IReadOnlyDictionary<string, QuoteDiffChange> Changes);
