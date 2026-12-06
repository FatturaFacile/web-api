// <copyright file="RfqUploads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the multipart uploads of the RFQ endpoints.
/// </summary>
public static class RfqUploads
{
    private static readonly string[] TrueTexts = ["1", "true", "on", "yes"];

    /// <summary>
    /// Reads an uploaded file into memory. Only a little more than the largest accepted size is read, so an oversized upload
    /// fails the size rule without being held whole.
    /// </summary>
    /// <param name="file">The uploaded file, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when none was sent.</returns>
    public static async Task<RfqFile?> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var length = (int)Math.Min(file.Length, (RfqUploadRules.MaxKilobytes * 1024L) + 1L);
        var buffer = new byte[length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new RfqFile(file.FileName, file.ContentType, buffer);
    }

    /// <summary>
    /// Turns the text fields of a form into a JSON object, so the form is read like a JSON body ("lines" sent as a JSON string
    /// becomes an array).
    /// </summary>
    /// <param name="form">The form.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var (key, values) in form)
        {
            var text = values.ToString();
            fields[key] = string.Equals(key, "lines", StringComparison.Ordinal) && TryParse(text) is { } parsed
                ? parsed
                : JsonSerializer.SerializeToElement(text);
        }

        return JsonSerializer.SerializeToElement(fields);
    }

    /// <summary>
    /// Reads a flag sent as form text ("1", "true", "on" and "yes" are true).
    /// </summary>
    /// <param name="text">The form text, if the field was sent.</param>
    /// <param name="fallback">The value when the field was not sent.</param>
    /// <returns>The flag.</returns>
    public static bool Flag(string? text, bool fallback) =>
        text is null ? fallback : TrueTexts.Contains(text.Trim().ToLowerInvariant(), StringComparer.Ordinal);

    private static JsonElement? TryParse(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
