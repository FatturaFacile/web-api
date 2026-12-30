// <copyright file="StatutoryReferenceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The line catalogue, account rules, ratios and wordings shipped with the module.</summary>
public static class StatutoryReferenceData
{
    private const string Prefix = "FatturaFacile.Application.StatutoryFinancials.Reference.";

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Gets the lines of every statement, by position.</summary>
    public static IReadOnlyList<LineDefinition> Lines { get; } = [.. Read<LineDefinition>("lines.json").OrderBy(l => l.SortOrder)];

    /// <summary>Gets the account mapping rules, longest prefix first.</summary>
    public static IReadOnlyList<AccountMappingRule> Mappings { get; } =
        [.. Read<AccountMappingRule>("account-mappings.json").OrderByDescending(m => m.CodePrefix.Length).ThenByDescending(m => m.Priority)];

    /// <summary>Gets the ratio definitions.</summary>
    public static IReadOnlyList<RatioReference> Ratios { get; } = [.. Read<RatioReference>("ratios.json").OrderBy(r => r.SortOrder)];

    /// <summary>Gets the wordings.</summary>
    public static IReadOnlyList<TextTemplateReference> Templates { get; } = [.. Read<TextTemplateReference>("text-templates.json").OrderBy(t => t.SortOrder)];

    /// <summary>Gets the lines of a statement of a family.</summary>
    /// <param name="family">IT or CH.</param>
    /// <param name="statement">The statement.</param>
    /// <param name="variant">The method.</param>
    /// <returns>The lines by code, by position.</returns>
    public static IReadOnlyDictionary<string, LineDefinition> Definitions(string family, string statement, string variant = "any") =>
        Lines
            .Where(l => string.Equals(l.Statement, statement, StringComparison.Ordinal) && Matches(l.Family, family, "ALL") && Matches(l.Variant, variant, "any"))
            .ToDictionary(l => l.Code, StringComparer.Ordinal);

    private static bool Matches(string value, string wanted, string wildcard) =>
        string.Equals(value, wanted, StringComparison.Ordinal) || string.Equals(value, wildcard, StringComparison.Ordinal);

    private static List<T> Read<T>(string file)
    {
        using var stream = typeof(StatutoryReferenceData).Assembly.GetManifestResourceStream(Prefix + file)
            ?? throw new InvalidOperationException($"The reference file '{file}' is missing.");
        return JsonSerializer.Deserialize<List<T>>(stream, Options) ?? [];
    }
}
