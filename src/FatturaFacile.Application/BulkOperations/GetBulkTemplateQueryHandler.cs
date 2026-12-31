// <copyright file="GetBulkTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="GetBulkTemplateQuery"/>.</summary>
/// <param name="texts">The texts.</param>
public sealed class GetBulkTemplateQueryHandler(BulkTexts texts) : IRequestHandler<GetBulkTemplateQuery, BulkFile>
{
    /// <inheritdoc/>
    public Task<BulkFile> Handle(GetBulkTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string SheetName(string text) => text.Length > 31 ? text[..31] : text;

    private async Task<BulkFile> HandleCoreAsync(GetBulkTemplateQuery request, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(request.Entity);
        if (entity is not { Importable: true })
        {
            throw new EntityNotFoundException("bulk_entity_not_found", "This entity has no import template.", parameters: null);
        }

        var locale = request.Locale is { } requested ? LocaleCode.ResolveBestMatch(requested) : null;
        Task<string> Text(string key, IReadOnlyDictionary<string, string>? parameters = null) => texts.TextAsync(key, locale, parameters, cancellationToken);
        static IReadOnlyDictionary<string, string> One(string name, string value) => new Dictionary<string, string>(StringComparer.Ordinal) { [name] = value };

        var hints = new List<string>();
        var labels = new List<string>();
        var examples = new List<string>();
        var instructions = new List<IReadOnlyList<object?>>();
        foreach (var field in entity.Fields)
        {
            var type = await Text("TYPE_FIELD." + BulkValueNames.Of(field.Type)).ConfigureAwait(false);
            var parts = new List<string> { type, await Text(field.Required ? "TEMPLATE.required" : "TEMPLATE.optional").ConfigureAwait(false) };
            if (field.MaxLength is { } max)
            {
                parts.Add(await Text("TEMPLATE.max_length", One("max", max.ToString(CultureInfo.InvariantCulture))).ConfigureAwait(false));
            }

            if (field.AcceptedValues.Count > 0)
            {
                parts.Add(await Text("TEMPLATE.values", One("values", string.Join('|', field.AcceptedValues))).ConfigureAwait(false));
            }

            // A leading "#" marks the hint and example rows, which the import skips.
            var prefix = hints.Count == 0 ? "#" : string.Empty;
            var label = await Text("FIELD." + field.Name).ConfigureAwait(false);
            hints.Add(prefix + string.Join(" · ", parts));
            labels.Add(label);
            examples.Add(prefix + field.Example);
            var required = await Text(field.Required ? "TEMPLATE.yes" : "TEMPLATE.no").ConfigureAwait(false);
            instructions.Add([field.Name, label, type, required, string.Join(" | ", field.AcceptedValues), field.Example]);
        }

        var xlsx = string.Equals(request.Format, "xlsx", StringComparison.Ordinal);
        var name = $"template-{entity.Key}.{(xlsx ? "xlsx" : "csv")}";
        if (!xlsx)
        {
            return new BulkFile(BulkCsvWriter.Write([hints, labels, examples], request.Delimiter ?? ";", request.Bom), BulkFile.Csv, name);
        }

        var columns = new List<string>();
        foreach (var key in new[] { "field", "label", "type", "required", "values", "example" })
        {
            columns.Add(await Text("TEMPLATE.col_" + key).ConfigureAwait(false));
        }

        var content = new XlsxWorkbookWriter()
            .AddSheet(SheetName(await Text("TEMPLATE.sheet_data").ConfigureAwait(false)), hints, [[.. labels], [.. examples]])
            .AddSheet(SheetName(await Text("TEMPLATE.sheet_instructions").ConfigureAwait(false)), columns, instructions)
            .ToArray();
        return new BulkFile(content, BulkFile.Xlsx, name);
    }
}
