// <copyright file="ExportCustomFieldRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.CustomFields;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="ExportCustomFieldRecordsQuery"/>.</summary>
/// <param name="records">The records.</param>
/// <param name="store">The values.</param>
/// <param name="layouts">The active definitions.</param>
/// <param name="references">The referenced records.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportCustomFieldRecordsQueryHandler(
    CustomFieldRecords records,
    CustomFieldValueStore store,
    CustomFieldLayouts layouts,
    CustomFieldReferences references,
    TimeProvider clock) : IRequestHandler<ExportCustomFieldRecordsQuery, CustomFieldExportFile>
{
    private const int MaxRows = 20000;
    private const string CustomPrefix = "cf.";
    private const string IdColumn = "id";
    private const string Separator = " | ";

    /// <inheritdoc/>
    public Task<CustomFieldExportFile> Handle(ExportCustomFieldRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static byte[] Csv(IReadOnlyList<string> header, IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        var builder = new StringBuilder();
        foreach (var row in rows.Prepend([.. header.Cast<object?>()]))
        {
            _ = builder.AppendJoin(';', row.Select(cell => Quote(Convert.ToString(cell, CultureInfo.InvariantCulture) ?? string.Empty))).Append('\n');
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(builder.ToString())];
    }

    private static string Quote(string value) =>
        value.AsSpan().IndexOfAny(";\"\r\n") < 0 ? value : "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";

    private static object? Cell(object? value) => value switch
    {
        null => string.Empty,
        bool flag => flag ? 1L : 0L,
        string text => LedgerAccountsExporter.Neutralize(text),
        _ => value,
    };

    private static List<CustomFieldDefinition> Picked(IReadOnlyList<CustomFieldDefinition> definitions, IReadOnlyList<string> columns)
    {
        var byKey = definitions.ToDictionary(d => CustomPrefix + d.Key, StringComparer.Ordinal);
        return [.. columns.Distinct(StringComparer.Ordinal).Where(byKey.ContainsKey).Select(c => byKey[c])];
    }

    private static IReadOnlyList<object?> Row(
        CustomFieldRecord record,
        IReadOnlyList<string> fixedColumns,
        IReadOnlyList<CustomFieldDefinition> customColumns,
        IReadOnlyDictionary<string, object?> values,
        IReadOnlyDictionary<(string Target, string Value), string> labels) =>
    [
        .. fixedColumns.Select(c => Cell(string.Equals(c, IdColumn, StringComparison.Ordinal) ? record.Id.ToString() : record.Standard.GetValueOrDefault(c))),
        .. customColumns.Select(d => Cell(Display(d, values.GetValueOrDefault(d.Key), labels))),
    ];

    private static object? Display(
        CustomFieldDefinition definition,
        object? value,
        IReadOnlyDictionary<(string Target, string Value), string> labels)
    {
        if (value is string id && string.Equals(definition.Type, CustomFieldTypes.EntityReference, StringComparison.Ordinal))
        {
            var config = CustomFieldJson.ParseObject(definition.ConfigJson);
            var target = config.TryGetProperty("target_entity", out var raw) && raw.ValueKind == JsonValueKind.String ? raw.GetString()! : string.Empty;
            return labels.GetValueOrDefault((target, id)) ?? id;
        }

        return value is IReadOnlyList<object?> list ? string.Join(Separator, list.Select(CustomFieldScalars.Text)) : value;
    }

    private async Task<CustomFieldExportFile> HandleCoreAsync(ExportCustomFieldRecordsQuery request, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. request.Ids.Select(Guid.Parse).Distinct()];
        var rows = await records.ListAsync(request.Entity, ids, request.Filters, MaxRows, cancellationToken).ConfigureAwait(false);
        var definitions = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        var values = await store.LoadAsync(request.Entity, [.. rows.Select(r => r.Id)], cancellationToken).ConfigureAwait(false);
        var labels = await references.LabelsAsync(definitions, [.. rows.Select(r => values(r.Id))], cancellationToken).ConfigureAwait(false);

        var standard = CustomFieldEntities.StandardFields(request.Entity);
        var all = request.Columns.Count == 0;
        List<string> fixedColumns = all
            ? [IdColumn, .. standard]
            : [.. request.Columns.Where(c => string.Equals(c, IdColumn, StringComparison.Ordinal) || standard.Contains(c, StringComparer.Ordinal)).Distinct(StringComparer.Ordinal)];
        var customColumns = all ? definitions : Picked(definitions, request.Columns);

        IReadOnlyList<string> header = [.. fixedColumns, .. customColumns.Select(d => LedgerAccountsExporter.Neutralize(d.Label))];
        IReadOnlyList<IReadOnlyList<object?>> cells = [.. rows.Select(record => Row(record, fixedColumns, customColumns, values(record.Id), labels))];

        var xlsx = string.Equals(request.Format, "xlsx", StringComparison.Ordinal);
        var name = string.Create(CultureInfo.InvariantCulture, $"{request.Entity}-{clock.GetUtcNow():yyyyMMdd-HHmmss}.{(xlsx ? "xlsx" : "csv")}");
        return xlsx
            ? new CustomFieldExportFile(
                new XlsxWorkbookWriter().AddSheet(request.Entity, header, cells).ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                name)
            : new CustomFieldExportFile(Csv(header, cells), "text/csv; charset=UTF-8", name);
    }
}
