// <copyright file="ExportCustomFieldRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Exports records with their custom fields.</summary>
/// <param name="Entity">The entity.</param>
/// <param name="Format">"csv" (default) or "xlsx".</param>
/// <param name="Columns">The standard columns and "cf.key" columns wanted; empty for all.</param>
/// <param name="Ids">The only records wanted; empty for all.</param>
/// <param name="Filters">The custom field filters and sort.</param>
public sealed record ExportCustomFieldRecordsQuery(
    string Entity,
    string? Format,
    IReadOnlyList<string> Columns,
    IReadOnlyList<string> Ids,
    CustomFieldListQuery Filters) : IQuery<CustomFieldExportFile>;
