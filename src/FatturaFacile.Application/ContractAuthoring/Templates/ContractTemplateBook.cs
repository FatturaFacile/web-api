// <copyright file="ContractTemplateBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Reads and writes the clauses and the variables of contract templates: the stored variables are a JSON list that the assembler
/// reads, the clauses are rows in position order.
/// </summary>
/// <param name="templates">The templates.</param>
/// <param name="entries">The clauses placed in the templates.</param>
/// <param name="clauses">The clauses of the library.</param>
public sealed class ContractTemplateBook(
    IRepository<ContractTemplate> templates,
    IRepository<ContractTemplateClause> entries,
    IRepository<ContractClause> clauses)
{
    /// <summary>Writes the variables of a template as the JSON the assembler reads.</summary>
    /// <param name="variables">The variables of the form, or null.</param>
    /// <returns>The JSON, or null when there are no variables to store.</returns>
    public static string? EncodeVariables(IReadOnlyList<ContractTemplateVariableInput>? variables)
    {
        if (variables is null)
        {
            return null;
        }

        var list = new JsonArray();
        foreach (var variable in variables)
        {
            list.Add(new JsonObject
            {
                ["key"] = variable.Key,
                ["label"] = variable.Label,
                ["required"] = variable.Required ?? false,
                ["default"] = variable.Default,
            });
        }

        return list.ToJsonString();
    }

    /// <summary>Reads the stored variables of a template.</summary>
    /// <param name="stored">The stored JSON, or null.</param>
    /// <returns>The variables; entries without a key are skipped.</returns>
    public static IReadOnlyList<ContractTemplateVariableDto> DecodeVariables(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return [];
        }

        using var document = JsonDocument.Parse(stored);
        var variables = new List<ContractTemplateVariableDto>();
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            return variables;
        }

        for (var index = 0; index < document.RootElement.GetArrayLength(); index++)
        {
            var entry = document.RootElement[index];
            if (entry.ValueKind == JsonValueKind.Object && Text(entry, "key") is { } key)
            {
                var required = entry.TryGetProperty("required", out var flag) && flag.ValueKind == JsonValueKind.True;
                variables.Add(new ContractTemplateVariableDto(key, Text(entry, "label"), required, Text(entry, "default")));
            }
        }

        return variables;
    }

    /// <summary>Gets a template of the active company.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked template.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The template does not exist.</exception>
    public async Task<ContractTemplate> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.TemplateNotFound();

    /// <summary>Builds the views of templates with their ordered clauses.</summary>
    /// <param name="rows">The templates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the templates.</returns>
    public Task<IReadOnlyList<ContractTemplateDto>> PresentAsync(IReadOnlyCollection<ContractTemplate> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Replaces the clauses of a template with the given list, in that order.</summary>
    /// <param name="template">The template.</param>
    /// <param name="inputs">The clauses to place.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the rows are staged.</returns>
    public Task ReplaceClausesAsync(ContractTemplate template, IReadOnlyList<ContractTemplateClauseInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(inputs);
        return ReplaceClausesCoreAsync(template, inputs, cancellationToken);
    }

    private static string? Text(JsonElement entry, string name) =>
        !entry.TryGetProperty(name, out var value)
            ? null
            : value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.True => "1",
                JsonValueKind.False => null,
                JsonValueKind.Null => null,
                JsonValueKind.Object => null,
                JsonValueKind.Array => null,
                JsonValueKind.Undefined => null,
                _ => null,
            };

    private static ContractTemplateClauseDto PresentEntry(ContractTemplateClause entry, IReadOnlyDictionary<Guid, ContractClause> library)
    {
        _ = library.TryGetValue(entry.ClauseId, out var clause);
        return new ContractTemplateClauseDto(entry.Id, entry.ClauseId, entry.Position, entry.IsOptional, clause?.Code, clause?.Title);
    }

    private static ContractTemplateDto Present(ContractTemplate template, ILookup<Guid, ContractTemplateClause> placed, IReadOnlyDictionary<Guid, ContractClause> library)
    {
        var ordered = placed[template.Id].OrderBy(e => e.Position).Select(e => PresentEntry(e, library)).ToList();
        return new ContractTemplateDto(template.Id, template.Name, template.ContractKind, template.Status, DecodeVariables(template.Variables), ordered, template.CreatedAt, template.UpdatedAt);
    }

    private async Task<IReadOnlyList<ContractTemplateDto>> PresentCoreAsync(IReadOnlyCollection<ContractTemplate> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(t => t.Id).ToList();
        var placed = await entries.ListAsync(e => ids.Contains(e.TemplateId), cancellationToken).ConfigureAwait(false);
        var clauseIds = placed.Select(e => e.ClauseId).Distinct().ToList();
        var library = (await clauses.ListAsync(c => clauseIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var byTemplate = placed.ToLookup(e => e.TemplateId);
        return [.. rows.Select(template => Present(template, byTemplate, library))];
    }

    private async Task ReplaceClausesCoreAsync(ContractTemplate template, IReadOnlyList<ContractTemplateClauseInput> inputs, CancellationToken cancellationToken)
    {
        var templateId = template.Id;
        foreach (var old in await entries.ListAsync(e => e.TemplateId == templateId, cancellationToken).ConfigureAwait(false))
        {
            entries.Remove(old);
        }

        var position = 1;
        foreach (var input in inputs)
        {
            await entries.AddAsync(new ContractTemplateClause(templateId, input.ClauseId!.Value, position++, input.IsOptional ?? false), cancellationToken).ConfigureAwait(false);
        }
    }
}
