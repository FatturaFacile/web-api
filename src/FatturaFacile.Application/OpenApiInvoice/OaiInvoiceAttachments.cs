// <copyright file="OaiInvoiceAttachments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Presents the stored attachments of an invoice: the signed download addresses stay inside.</summary>
public static class OaiInvoiceAttachments
{
    /// <summary>Reads the public members of the attachments.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>A list of name, type, size and whether the file is stored.</returns>
    public static JsonElement Present(string? json)
    {
        var list = string.IsNullOrWhiteSpace(json) ? [] : JsonNode.Parse(json) as JsonArray ?? [];
        var shown = new JsonArray([.. list.OfType<JsonObject>().Select(Shown)]);
        return JsonSerializer.SerializeToElement(shown);
    }

    private static JsonNode Shown(JsonObject attachment) => new JsonObject
    {
        ["fileName"] = attachment["fileName"]?.DeepClone(),
        ["mimeType"] = attachment["mimeType"]?.DeepClone(),
        ["fileSize"] = attachment["fileSize"]?.DeepClone(),
        ["stored"] = !string.IsNullOrEmpty(OaiText.Read(attachment, "stored_path")),
    };
}
