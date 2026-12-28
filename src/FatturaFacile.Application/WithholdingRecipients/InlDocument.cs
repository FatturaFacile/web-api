// <copyright file="InlDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Builds the content of the preventive communication of occasional work (Art. 14 D.Lgs. 81/2008); the field names are the official Italian ones.</summary>
public static class InlDocument
{
    /// <summary>Builds the payload.</summary>
    /// <param name="company">The client company.</param>
    /// <param name="profile">The worker.</param>
    /// <param name="notification">The communication.</param>
    /// <returns>The payload.</returns>
    public static JsonObject Payload(Tenant? company, RecipientProfile profile, OccasionalInlNotification notification)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(notification);
        return new JsonObject
        {
            ["riferimento_normativo"] = "Art. 14 D.Lgs. 81/2008",
            ["destinatario"] = WithholdingRecipientParameters.InlRecipientEmail,
            ["committente"] = new JsonObject
            {
                ["denominazione"] = string.IsNullOrWhiteSpace(company?.LegalName) ? company?.Name ?? string.Empty : company.LegalName,
                ["codice_fiscale"] = company?.FiscalCode ?? string.Empty,
                ["partita_iva"] = company?.VatNumber ?? string.Empty,
            },
            ["prestatore"] = new JsonObject
            {
                ["nominativo"] = profile.DisplayName,
                ["codice_fiscale"] = profile.TaxCode ?? string.Empty,
                ["data_nascita"] = profile.BirthDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            },
            ["prestazione"] = new JsonObject
            {
                ["descrizione"] = notification.ActivityDescription,
                ["luogo"] = notification.WorkPlace ?? string.Empty,
                ["data_inizio"] = notification.WorkStartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["data_fine"] = notification.WorkEndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["compenso_presunto"] = notification.EstimatedCompensation.ToString("0.00", CultureInfo.InvariantCulture),
            },
        };
    }

    /// <summary>Writes the payload as XML; every key becomes an element named in PascalCase.</summary>
    /// <param name="payload">The payload.</param>
    /// <returns>The XML text.</returns>
    public static string Xml(JsonObject payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return WithholdingXml.Write(Element("ComunicazioneLavoroAutonomoOccasionale", payload));
    }

    private static XElement Element(string name, JsonNode? node) => node is JsonObject children
        ? new XElement(name, children.Select(child => Element(PascalCase(child.Key), child.Value)))
        : new XElement(name, WithholdingXml.Clean(node?.ToString()));

    private static string PascalCase(string key) =>
        string.Concat(key.Split('_').Select(word => string.Concat(char.ToUpperInvariant(word[0]).ToString(), word.AsSpan(1))));
}
