// <copyright file="ChartTemplateImportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Templates;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The optional body of a chart template import: "include_default_mappings" and "locale" (Laravel
/// "ProvisionChartTemplateRequest").
/// </summary>
public sealed class ChartTemplateImportPayload
{
    private readonly JsonFieldReader _reader;
    private readonly bool? _includeDefaultMappings;
    private readonly string? _language;

    private ChartTemplateImportPayload(JsonFieldReader reader, bool? includeDefaultMappings, string? language)
    {
        _reader = reader;
        _includeDefaultMappings = includeDefaultMappings;
        _language = language;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ChartTemplateImportPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new ChartTemplateImportPayload(
            reader,
            reader.ReadBoolean(body, "include_default_mappings").Value,
            reader.ReadString(body, "locale").Value);
    }

    /// <summary>
    /// Builds the import command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="key">The template key.</param>
    /// <param name="requestLanguage">The language of the request.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ImportChartTemplateCommand> EnsureTypesAsync(string key, string requestLanguage, IValidator<ImportChartTemplateCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ImportChartTemplateCommand(key, _includeDefaultMappings, _language, requestLanguage), validator, cancellationToken);
}
