// <copyright file="OaiConfigurationMirror.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Applies a configuration answer of the service to the local row. A member left out keeps the stored value.</summary>
public static class OaiConfigurationMirror
{
    private static readonly string[] Flags = ["receipts", "e_receipts", "customer_invoice", "supplier_invoice", "legal_storage"];

    /// <summary>Applies an answer.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The configuration as the service describes it.</param>
    /// <param name="syncedAt">The instant of the answer.</param>
    public static void Apply(OaiCompanyConfiguration row, JsonObject answer, DateTime syncedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        row.FiscalId = Prefer(OaiText.Read(answer, "fiscal_id"), row.FiscalId, 40);
        row.Name = Prefer(OaiText.Read(answer, "name"), row.Name, 255);
        row.Email = Prefer(OaiText.Read(answer, "email"), row.Email, 255);
        row.RemoteId = OaiText.Cut(OaiText.Read(answer, "id"), 100) ?? row.RemoteId;
        row.VatId = OaiText.Cut(OaiText.Read(answer, "vat_id"), 40) ?? row.VatId;
        row.Active = OaiText.ReadBool(answer, "active") ?? true;
        ApplyDocuments(row, answer);
        row.LastSyncedAt = syncedAt;
    }

    private static string Prefer(string? value, string known, int length) =>
        string.IsNullOrEmpty(value) ? known : OaiText.Cut(value, length)!;

    private static void ApplyDocuments(OaiCompanyConfiguration row, JsonObject answer)
    {
        var flags = (string.IsNullOrEmpty(row.FlagsJson) ? null : JsonNode.Parse(row.FlagsJson)) as JsonObject ?? [];
        foreach (var name in Flags)
        {
            if (OaiText.ReadBool(answer, name) is { } flag)
            {
                flags[name] = flag;
            }
        }

        row.FlagsJson = flags.Count == 0 ? null : flags.ToJsonString();
        row.AddressJson = ((answer["merchant_address"] ?? answer["address"]) as JsonObject)?.ToJsonString() ?? row.AddressJson;
        row.StoresJson = (answer["stores"] as JsonArray)?.ToJsonString() ?? row.StoresJson;
        row.AnnuaireJson = (answer["annuaire"] as JsonObject)?.ToJsonString() ?? row.AnnuaireJson;
        row.ReceiptsTaxCode = OaiText.Cut(OaiText.Read(answer["receipts_authentication"] as JsonObject, "taxCode"), 16) ?? row.ReceiptsTaxCode;
        if (answer["api_configurations"] is JsonArray bindings)
        {
            row.ApiConfigurationsJson = OaiCallbackBindings.Redact(bindings).ToJsonString();
        }
    }
}
