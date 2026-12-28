// <copyright file="PrintTemplateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// The rules of a template payload: page setup, colours, fonts, blocks and style sheet. Each failure carries the path
/// under which it is reported and the broken VAL rule.
/// </summary>
public static partial class PrintTemplateRules
{
    /// <summary>The most blocks of a template.</summary>
    public const int MaxBlocks = 60;

    private const int MaxBlocksLength = 200_000;
    private const int MaxCss = 20_000;

    private static readonly string[] Languages = ["it", "de", "fr", "en"];
    private static readonly string[] PageFormats = ["A4", "A5", "Letter", "Legal"];
    private static readonly string[] Orientations = ["portrait", "landscape"];

    [GeneratedRegex(@"^[a-z0-9][a-z0-9_-]{0,79}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    [GeneratedRegex(@"^[A-Za-z0-9 \-]{1,60}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FontPattern { get; }

    [GeneratedRegex(@"^#[0-9a-fA-F]{6}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColorPattern { get; }

    /// <summary>Tells whether a text is a six digit hexadecimal colour.</summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsColor(string value) => ColorPattern.IsMatch(value);

    /// <summary>Tells whether a text is a plain font family name.</summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsFont(string value) => FontPattern.IsMatch(value);

    /// <summary>Checks a template payload.</summary>
    /// <param name="input">The payload.</param>
    /// <param name="prefix">The prefix of the paths.</param>
    /// <param name="requireName">Whether the name and the blocks are mandatory.</param>
    /// <returns>The paths and the broken rules.</returns>
    public static IEnumerable<(string Path, string Rule)> Check(PrintTemplateInput input, string prefix, bool requireName)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(prefix);
        return Text(input, requireName)
            .Concat(Settings(input))
            .Concat(Blocks(input, requireName))
            .Select(f => (prefix + f.Path, f.Rule));
    }

    private static string? Optional(string? value, IReadOnlyCollection<string> allowed) =>
        value is null || allowed.Contains(value, StringComparer.Ordinal) ? null : "in";

    private static IEnumerable<(string Path, string Rule)> Text(PrintTemplateInput input, bool requireName)
    {
        if ((requireName || input.Name.HasValue) && string.IsNullOrWhiteSpace(input.Name.Value))
        {
            yield return ("name", "required");
        }

        if (input.Name.Value?.Length > 160)
        {
            yield return ("name", "max");
        }

        if (input.Code.Value is { } code && !CodePattern.IsMatch(code))
        {
            yield return ("code", "regex");
        }

        if (input.Description.Value?.Length > 2000)
        {
            yield return ("description", "max");
        }

        if (input.Brand.Value?.Length > 120)
        {
            yield return ("brand", "max");
        }

        if (input.ProductLine.Value?.Length > 120)
        {
            yield return ("product_line", "max");
        }

        if (input.CustomCss.Value?.Length > MaxCss)
        {
            yield return ("custom_css", "max");
        }
    }

    private static IEnumerable<(string Path, string Rule)> Settings(PrintTemplateInput input)
    {
        if (Optional(input.DocumentType.Value, CustomFieldCatalogs.DocumentTypes.ToArray()) is { } type)
        {
            yield return ("document_type", type);
        }

        if (Optional(input.Language.Value, Languages) is { } language)
        {
            yield return ("language", language);
        }

        if (input.PageFormat.HasValue && !PageFormats.Contains(input.PageFormat.Value ?? string.Empty, StringComparer.Ordinal))
        {
            yield return ("page_format", "in");
        }

        if (input.Orientation.HasValue && !Orientations.Contains(input.Orientation.Value ?? string.Empty, StringComparer.Ordinal))
        {
            yield return ("orientation", "in");
        }

        foreach (var failure in Objects(input))
        {
            yield return failure;
        }
    }

    private static IEnumerable<(string Path, string Rule)> Objects(PrintTemplateInput input)
    {
        foreach (var (name, value) in new[] { ("margins", input.Margins.Value), ("fonts", input.Fonts.Value), ("palette", input.Palette.Value) })
        {
            if (value is { } given && !CustomFieldJson.IsObjectOrEmpty(given))
            {
                yield return (name, "array");
            }
        }

        if (input.Margins.Value is { } margins)
        {
            foreach (var side in new[] { "top", "right", "bottom", "left" })
            {
                if (PrintJson.Get(margins, side) is not null && PrintJson.Number(margins, side) is not (>= 0 and <= 80))
                {
                    yield return ("margins." + side, PrintJson.Number(margins, side) is null ? "numeric" : "between");
                }
            }
        }

        if (input.Fonts.Value is { } fonts)
        {
            foreach (var name in new[] { "body", "heading" })
            {
                if (PrintJson.Get(fonts, name) is not null && !IsFont(PrintJson.Text(fonts, name)))
                {
                    yield return ("fonts." + name, "regex");
                }
            }

            if (PrintJson.Get(fonts, "source") is not null && PrintJson.Text(fonts, "source") is not ("system" or "google"))
            {
                yield return ("fonts.source", "in");
            }

            if (PrintJson.Get(fonts, "size") is not null && PrintJson.Number(fonts, "size") is not (>= 6 and <= 24))
            {
                yield return ("fonts.size", PrintJson.Number(fonts, "size") is null ? "numeric" : "between");
            }
        }

        if (input.Palette.Value is { } palette)
        {
            foreach (var name in new[] { "primary", "secondary", "accent" })
            {
                if (PrintJson.Get(palette, name) is not null && !IsColor(PrintJson.Text(palette, name)))
                {
                    yield return ("palette." + name, "regex");
                }
            }
        }
    }

    private static IEnumerable<(string Path, string Rule)> Blocks(PrintTemplateInput input, bool required)
    {
        if (input.Blocks.Value is not { } blocks)
        {
            if (required || input.Blocks.HasValue)
            {
                yield return ("blocks", "required");
            }

            yield break;
        }

        if (blocks.ValueKind != JsonValueKind.Array)
        {
            yield return ("blocks", "array");
            yield break;
        }

        var length = blocks.GetArrayLength();
        if (length == 0)
        {
            yield return ("blocks", "required");
        }

        if (length > MaxBlocks || blocks.GetRawText().Length > MaxBlocksLength)
        {
            yield return ("blocks", "max");
            yield break;
        }

        for (var index = 0; index < length; index++)
        {
            foreach (var failure in Block(blocks[index]))
            {
                yield return (string.Create(CultureInfo.InvariantCulture, $"blocks.{index}.{failure.Path}"), failure.Rule);
            }
        }
    }

    private static IEnumerable<(string Path, string Rule)> Block(JsonElement element)
    {
        var id = PrintJson.Text(element, "id");
        if (id.Length == 0)
        {
            yield return ("id", "required");
        }
        else if (id.Length > 64)
        {
            yield return ("id", "max");
        }

        var type = PrintJson.Text(element, "type");
        if (!CustomFieldCatalogs.Blocks.ContainsKey(type))
        {
            yield return ("type", type.Length == 0 ? "required" : "in");
        }

        foreach (var name in new[] { "props", "style", "visibility" })
        {
            if (PrintJson.Get(element, name) is { } value && !CustomFieldJson.IsObjectOrEmpty(value))
            {
                yield return (name, "array");
            }
        }
    }
}
