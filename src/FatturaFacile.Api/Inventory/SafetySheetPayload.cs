// <copyright file="SafetySheetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.SafetySheets;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the bodies of the safety data sheet endpoints: the JSON body that creates a sheet and the multipart form that uploads a revision.
/// </summary>
public static partial class SafetySheetPayload
{
    private const string HazardClassesField = "hazard_classes";

    [GeneratedRegex(@"^hazard_classes(?<index>\[\d*\])?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HazardClassKey { get; }

    /// <summary>
    /// Reads the body that creates a safety data sheet.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateSafetyDataSheetCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateSafetyDataSheetCommand
        {
            ProductId = reader.ReadGuid(body, "product_id"),
            Language = reader.ReadString(body, "language"),
            Title = reader.ReadString(body, "title"),
        };
    }

    /// <summary>
    /// Reads the form that uploads a revision of a safety data sheet.
    /// </summary>
    /// <param name="form">The form fields as a JSON object (see <see cref="ToJson"/>).</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The sheet.</param>
    /// <param name="file">The uploaded file, if any.</param>
    /// <returns>The command.</returns>
    public static AddSafetyDataSheetVersionCommand AddVersion(JsonElement form, JsonFieldReader reader, Guid id, SafetySheetFile? file)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AddSafetyDataSheetVersionCommand(id, file)
        {
            RevisionDate = reader.ReadDateOnly(form, "revision_date"),
            HazardClasses = reader.ReadStringList(form, HazardClassesField),
            SignalWord = reader.ReadString(form, "signal_word"),
            Notes = reader.ReadString(form, "notes"),
        };
    }

    /// <summary>
    /// Reads an uploaded file into memory. Only a little more than the largest accepted size is read, so an oversized upload fails the
    /// size rule without being held whole.
    /// </summary>
    /// <param name="file">The uploaded file, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when none was sent.</returns>
    public static async Task<SafetySheetFile?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var length = (int)Math.Min(file.Length, (SafetySheetUploadRules.MaxKilobytes * 1024L) + 1L);
        var buffer = new byte[length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new SafetySheetFile(file.FileName, file.ContentType, buffer);
    }

    /// <summary>
    /// Turns the text fields of a form into a JSON object, so the form is read like a JSON body: "hazard_classes", "hazard_classes[]"
    /// and "hazard_classes[0]" collect into one array.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var classes = new List<string>();
        var classesSent = false;
        foreach (var (key, values) in form)
        {
            var match = HazardClassKey.Match(key);
            if (!match.Success)
            {
                fields[key] = JsonSerializer.SerializeToElement(values.ToString());
            }
            else if (match.Groups["index"].Success)
            {
                classesSent = true;
                classes.AddRange(values.Select(v => v ?? string.Empty).Where(v => v.Length > 0));
            }
            else if (TryParseList(values.ToString()) is { } parsed)
            {
                classesSent = true;
                classes.AddRange(parsed);
            }
            else
            {
                fields[key] = JsonSerializer.SerializeToElement(values.ToString());
            }
        }

        if (classesSent)
        {
            fields[HazardClassesField] = JsonSerializer.SerializeToElement(classes);
        }

        return JsonSerializer.SerializeToElement(fields);
    }

    private static List<string>? TryParseList(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            var items = new List<string>();
            for (var index = 0; index < document.RootElement.GetArrayLength(); index++)
            {
                var element = document.RootElement[index];
                items.Add(element.ValueKind == JsonValueKind.String ? element.GetString()! : element.GetRawText());
            }

            return items;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
