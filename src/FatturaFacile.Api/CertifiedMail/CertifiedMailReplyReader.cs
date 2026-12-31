// <copyright file="CertifiedMailReplyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>Reads a reply sent as JSON or as a multipart form with its attachments.</summary>
public static class CertifiedMailReplyReader
{
    /// <summary>The largest request: ten attachments of 20 MB and the text.</summary>
    public const long MaxBytes = 210L * 1024 * 1024;

    private const int MaxFiles = 10;

    /// <summary>Reads and validates a reply.</summary>
    /// <param name="id">The message answered.</param>
    /// <param name="request">The request.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplyMessageCommand> ReadAsync(Guid id, HttpRequest request, IValidator<ReplyMessageCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadCoreAsync(id, request, validator, cancellationToken);
    }

    private static async Task<ReplyMessageCommand> ReadCoreAsync(Guid id, HttpRequest request, IValidator<ReplyMessageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var body = default(JsonElement);
        var files = new List<OutboundAttachment>();
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            var recipients = form.Keys
                .Where(k => k.StartsWith("to_addresses", StringComparison.Ordinal))
                .SelectMany(k => form[k].ToArray())
                .Where(v => !string.IsNullOrEmpty(v))
                .ToArray();
            body = JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["subject"] = form["subject"].ToString(),
                ["body"] = form["body"].ToString(),
                ["template_id"] = form["template_id"].ToString() is { Length: > 0 } template ? template : null,
                ["to_addresses"] = recipients,
            });

            // One file over the limit is read, so the validator refuses the count.
            foreach (var file in form.Files.Take(MaxFiles + 1))
            {
                var content = new MemoryStream((int)file.Length);
                await using (content.ConfigureAwait(false))
                {
                    await file.CopyToAsync(content, cancellationToken).ConfigureAwait(false);
                    var name = Path.GetFileName(file.FileName);
                    var type = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;
                    files.Add(new OutboundAttachment(name.Length > 0 ? name : "file", type, content.ToArray()));
                }
            }
        }
        else
        {
            try
            {
                body = await JsonSerializer.DeserializeAsync<JsonElement>(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
            }
            catch (JsonException)
            {
                // A malformed body has no fields: the validator reports the required ones.
            }

            body = body.ValueKind == JsonValueKind.Object ? body : JsonSerializer.SerializeToElement(new Dictionary<string, string>(StringComparer.Ordinal));
        }

        var command = new ReplyMessageCommand(
            id,
            reader.ReadString(body, "subject").Value,
            reader.ReadString(body, "body").Value,
            reader.ReadGuid(body, "template_id").Value,
            reader.ReadStringList(body, "to_addresses").Value ?? [],
            files);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
