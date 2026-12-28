// <copyright file="GetBulkTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Builds the import template of an entity.</summary>
/// <param name="Entity">The entity key.</param>
/// <param name="Format">"csv" or "xlsx".</param>
/// <param name="Delimiter">The CSV delimiter.</param>
/// <param name="Bom">Whether a CSV starts with a byte order mark.</param>
/// <param name="Locale">The language of the headers.</param>
public sealed record GetBulkTemplateQuery(string Entity, string? Format, string? Delimiter, bool Bom, string? Locale) : IRequest<BulkFile>;
