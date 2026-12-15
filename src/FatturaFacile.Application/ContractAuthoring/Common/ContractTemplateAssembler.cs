// <copyright file="ContractTemplateAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Assembles the text of a contract from a template (Laravel "TemplateAssembler"): the clauses in position order, optional
/// ones only when asked for, a fallback wording when one is chosen, and the {{variable}} placeholders replaced by the values.
/// </summary>
/// <param name="templateClauses">The clauses of the templates.</param>
/// <param name="clauses">The clauses of the library.</param>
/// <param name="clauseVersions">The versions of the clauses.</param>
/// <param name="fallbacks">The fallback wordings of the clauses.</param>
public sealed partial class ContractTemplateAssembler(
    IRepository<ContractTemplateClause> templateClauses,
    IRepository<ContractClause> clauses,
    IRepository<ContractClauseVersion> clauseVersions,
    IRepository<ContractClauseFallback> fallbacks)
{
    [GeneratedRegex(@"\{\{\s*(?<name>[A-Za-z0-9_.-]+)\s*\}\}", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Placeholder { get; }

    /// <summary>Assembles the text of a template.</summary>
    /// <param name="template">The template; it must be active.</param>
    /// <param name="values">The values of the variables by name.</param>
    /// <param name="includeOptional">The template clauses that are kept although they are optional.</param>
    /// <param name="fallbackRanks">The rank of the fallback wording to use, by clause.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The template cannot be assembled.</exception>
    public Task<string> AssembleAsync(
        ContractTemplate template,
        IReadOnlyDictionary<string, string?> values,
        IReadOnlyCollection<Guid> includeOptional,
        IReadOnlyDictionary<Guid, int> fallbackRanks,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(includeOptional);
        ArgumentNullException.ThrowIfNull(fallbackRanks);
        return AssembleCoreAsync(template, values, includeOptional, fallbackRanks, cancellationToken);
    }

    private static Dictionary<string, string> ResolveValues(ContractTemplate template, IReadOnlyDictionary<string, string?> values)
    {
        var resolved = new Dictionary<string, string>(StringComparer.Ordinal);
        var missing = new List<string>();
        foreach (var (key, required, fallbackValue) in DeclaredVariables(template))
        {
            var value = values.TryGetValue(key, out var given) && given is not null ? given : fallbackValue;
            if (string.IsNullOrEmpty(value))
            {
                if (required)
                {
                    missing.Add(key);
                }
                else if (value is not null)
                {
                    // A declared flag that is switched off is given as an empty text and blanks its placeholder.
                    resolved[key] = value;
                }

                continue;
            }

            resolved[key] = value;
        }

        return missing.Count == 0 ? resolved : throw ContractAuthoringErrors.TemplateMissingVariables(string.Join(", ", missing));
    }

    private static List<(string Key, bool Required, string? Default)> DeclaredVariables(ContractTemplate template)
    {
        var declared = new List<(string Key, bool Required, string? Default)>();
        if (string.IsNullOrWhiteSpace(template.Variables))
        {
            return declared;
        }

        using var document = JsonDocument.Parse(template.Variables);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            return declared;
        }

        for (var index = 0; index < document.RootElement.GetArrayLength(); index++)
        {
            var entry = document.RootElement[index];
            if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("key", out var key) || key.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var required = entry.TryGetProperty("required", out var flag) && flag.ValueKind == JsonValueKind.True;
            declared.Add((key.GetString()!, required, entry.TryGetProperty("default", out var fallback) ? Scalar(fallback) : null));
        }

        return declared;
    }

    private static string? Scalar(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.True => "1",
        JsonValueKind.False => string.Empty,
        JsonValueKind.Null => null,
        JsonValueKind.Object => null,
        JsonValueKind.Array => null,
        JsonValueKind.Undefined => null,
        _ => null,
    };

    private async Task<string> AssembleCoreAsync(
        ContractTemplate template,
        IReadOnlyDictionary<string, string?> values,
        IReadOnlyCollection<Guid> includeOptional,
        IReadOnlyDictionary<Guid, int> fallbackRanks,
        CancellationToken cancellationToken)
    {
        if (!template.IsActive)
        {
            throw ContractAuthoringErrors.TemplateInactive();
        }

        var resolved = ResolveValues(template, values);
        var templateId = template.Id;
        var entries = (await templateClauses.ListAsync(t => t.TemplateId == templateId, cancellationToken).ConfigureAwait(false)).OrderBy(t => t.Position);
        var sections = new List<string>();
        foreach (var entry in entries)
        {
            if (entry.IsOptional && !includeOptional.Contains(entry.Id))
            {
                continue;
            }

            var clause = await clauses.GetByIdAsync(entry.ClauseId, cancellationToken).ConfigureAwait(false);
            if (clause is null || !string.Equals(clause.Status, ContractClauseStatuses.Approved, StringComparison.Ordinal))
            {
                throw ContractAuthoringErrors.TemplateClauseNotApproved(clause?.Code ?? "-");
            }

            var body = await ResolveBodyAsync(clause, fallbackRanks.TryGetValue(clause.Id, out var rank) ? rank : null, cancellationToken).ConfigureAwait(false);
            sections.Add(clause.Title.Trim() + "\n" + body);
        }

        var text = Placeholder.Replace(string.Join("\n\n", sections), match => resolved.TryGetValue(match.Groups[1].Value, out var value) ? value : match.Value);
        var left = Placeholder.Matches(text).Select(m => m.Groups[1].Value).Distinct(StringComparer.Ordinal).ToList();
        return left.Count == 0 ? text : throw ContractAuthoringErrors.TemplateUndeclaredPlaceholders(string.Join(", ", left));
    }

    private async Task<string> ResolveBodyAsync(ContractClause clause, int? fallbackRank, CancellationToken cancellationToken)
    {
        var clauseId = clause.Id;
        if (fallbackRank is { } rank)
        {
            var fallback = (await fallbacks.ListAsync(f => f.ClauseId == clauseId && f.Rank == rank, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            return fallback?.Body ?? throw ContractAuthoringErrors.NoFallbackRank();
        }

        var number = clause.CurrentVersionNo;
        var version = (await clauseVersions.ListAsync(v => v.ClauseId == clauseId && v.VersionNo == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return version?.Body ?? string.Empty;
    }
}
