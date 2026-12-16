// <copyright file="TemplateResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Finds and fills the notice texts and the captions of the documents. Everything a recipient reads lives in the database (seeded as
/// global rows, one per code, language and jurisdiction; a company overrides any of them with its own row), never in code. Placeholders
/// are written {{name}}; an unknown placeholder is left empty (Laravel "TemplateService").
/// </summary>
/// <param name="templates">The templates.</param>
public sealed partial class TemplateResolver(IRepository<DunningTemplate> templates)
{
    [SuppressMessage("Style", "IDE0028:Simplify collection initialization", Justification = "The dictionary needs the ordinal comparer (MA0002).")]
    private static readonly Dictionary<string, string> NoLabels = new(StringComparer.Ordinal);

    [GeneratedRegex(@"\{\{\s*(?<name>[a-z0-9_]+)\s*\}\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Placeholder { get; }

    /// <summary>Replaces the {{placeholders}} of a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="values">The values.</param>
    /// <returns>The filled text.</returns>
    public static string Fill(string text, IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return Placeholder.Replace(text ?? string.Empty, match => values.GetValueOrDefault(match.Groups["name"].Value, string.Empty));
    }

    /// <summary>Finds the text for a code and language: the company row before the global one, the text of the jurisdiction before the generic one, and the Italian text when the language has none.</summary>
    /// <param name="code">The code.</param>
    /// <param name="locale">The language.</param>
    /// <param name="jurisdiction">The jurisdiction of the notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">No text is configured for the code.</exception>
    public async Task<DunningTemplate> ResolveAsync(string code, string locale, string? jurisdiction, CancellationToken cancellationToken)
    {
        var wanted = DunningTemplateCodes.Locales.Contains(locale, StringComparer.Ordinal) ? locale : DunningTemplateCodes.DefaultLocale;
        foreach (var language in new[] { wanted, DunningTemplateCodes.DefaultLocale }.Distinct(StringComparer.Ordinal))
        {
            var rows = await templates.ListAsync(t => t.Code == code && t.Locale == language, cancellationToken).ConfigureAwait(false);
            var best = rows
                .Where(r => r.Jurisdiction is null || string.Equals(r.Jurisdiction, jurisdiction, StringComparison.Ordinal))
                .OrderByDescending(r => (r.TenantId is null ? 0 : 2) + (r.Jurisdiction is null ? 0 : 1))
                .FirstOrDefault();
            if (best is not null)
            {
                return best;
            }
        }

        throw DebtNoticeErrors.TemplateMissing(code);
    }

    /// <summary>Renders the subject and the body of a text.</summary>
    /// <param name="code">The code.</param>
    /// <param name="locale">The language.</param>
    /// <param name="jurisdiction">The jurisdiction of the notice.</param>
    /// <param name="values">The values of the placeholders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subject and the body.</returns>
    public async Task<(string Subject, string Body)> RenderAsync(string code, string locale, string? jurisdiction, IReadOnlyDictionary<string, string> values, CancellationToken cancellationToken)
    {
        var template = await ResolveAsync(code, locale, jurisdiction, cancellationToken).ConfigureAwait(false);
        return (Fill(template.Subject, values), Fill(template.Body, values));
    }

    /// <summary>Gets the captions of the generated documents in a language.</summary>
    /// <param name="locale">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The captions by key; empty when the stored text is not a JSON map of strings.</returns>
    public Task<IReadOnlyDictionary<string, string>> LabelsAsync(string locale, CancellationToken cancellationToken) =>
        LabelsAsync(DunningTemplateCodes.Labels, locale, cancellationToken);

    /// <summary>Gets the captions of a document, stored as a JSON map in the body of the text of a code.</summary>
    /// <param name="code">The code: "labels" for the notices, "betreibung" for the enforcement request.</param>
    /// <param name="locale">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The captions by key; empty when the stored text is not a JSON map of strings.</returns>
    public async Task<IReadOnlyDictionary<string, string>> LabelsAsync(string code, string locale, CancellationToken cancellationToken)
    {
        var template = await ResolveAsync(code, locale, jurisdiction: null, cancellationToken).ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(template.Body) ?? NoLabels;
        }
        catch (JsonException)
        {
            return NoLabels;
        }
    }
}
